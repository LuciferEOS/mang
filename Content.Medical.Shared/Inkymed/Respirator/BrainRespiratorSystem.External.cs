using Content.Shared.Body;
using Content.Shared.Body.Components;
using Content.Shared.Damage.Systems;

namespace Content.Medical.Shared.Inkymed.Respirator;

public sealed partial class BrainRespiratorSystem
{
    [Dependency] private BodySystem _body = default!;

    [SubscribeLocalEvent]
    private void OnShockDamageDealt(Entity<BodyComponent> ent, ref DamageDealtEvent args)
    {
        if (!args.ModifiedDamage.DamageDict.TryGetValue("Shock", out var shockdmg) // oh my lord
            || shockdmg <= 0)
            return;

        var theloss = shockdmg.Float() / 100f;
        foreach (var brain in _body.GetOrgans<BrainComponent>((ent.Owner, ent.Comp)))
            _brain.SetAirSaturation(brain.Owner, brain.Comp, brain.Comp.AirSaturation - theloss);
    }
}
