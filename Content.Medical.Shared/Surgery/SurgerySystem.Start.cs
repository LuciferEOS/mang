// SPDX-License-Identifier: AGPL-3.0-or-later

// inkymed
using Content.Medical.Shared.Body;
using Content.Medical.Shared.Inkymed.PartStatus;
using Content.Shared.Humanoid;
using Robust.Shared.Player;
// /inkymed
using Content.Medical.Common.CCVar;
using Content.Medical.Shared.Surgery.Tools;
using Content.Shared.Verbs;
using Robust.Shared.Configuration;

namespace Content.Medical.Shared.Surgery;

public sealed partial class SurgerySystem
{
    [Dependency] private IConfigurationManager _cfg = default!;
    [Dependency] private EntityQuery<SurgeryTargetComponent> _targetQuery = default!;

    private bool _noSelfOperate;

    private void InitializeStart()
    {
        // cvar is yes var is no, invert it
        Subs.CVar(_cfg, SurgeryCVars.CanOperateOnSelf, x => _noSelfOperate = !x, true);
    }

    private void AttemptStartSurgery(EntityUid user, EntityUid target) // inkymed edit - no surgerytoolcomponent
    {
        // inky
        // if (!IsLyingDown(target, user))
        //     return;
        // /inky

        if (_noSelfOperate && user == target)
        {
            _popup.PopupEntity(Loc.GetString("surgery-error-self-surgery"), user, user);
            return;
        }

        // inkymed
        if (HasComp<HumanoidProfileComponent>(target) && TryComp<BodyStatusComponent>(target, out var status))
        {
            if (_net.IsServer && TryComp<ActorComponent>(user, out var actor))
                RaiseNetworkEvent(new OpenPartStatusEvent(GetNetEntity(target), new(status.BodyStatus)), actor.PlayerSession);
            return;
        }
        // /inkymed

        _ui.OpenUi(target, SurgeryUIKey.Key, user);
    }

    [SubscribeLocalEvent]
    private void OnUtilityVerb(Entity<SurgeryTargetComponent> ent, ref GetVerbsEvent<UtilityVerb> args) // inkymed edit - no surgerytoolcomponent
    {
        var target = args.Target;
        if (!args.CanInteract ||
            !args.CanAccess ||
            !_targetQuery.HasComp(target))
            return;

        var user = args.User;

        var verb = new UtilityVerb()
        {
            Act = () => AttemptStartSurgery(user, target), // inkymed
            Icon = new SpriteSpecifier.Rsi(new("/Textures/Objects/Specific/Medical/Surgery/scalpel.rsi"), "scalpel"),
            Text = Loc.GetString("surgery-verb-text"),
            Message = Loc.GetString("surgery-verb-message"),
            DoContactInteraction = true
        };

        args.Verbs.Add(verb);
    }
}
