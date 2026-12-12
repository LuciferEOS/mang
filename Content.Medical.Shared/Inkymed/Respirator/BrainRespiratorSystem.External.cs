using Content.Shared.Body;
using Content.Shared.Body.Components;
using Content.Shared.Electrocution;

namespace Content.Medical.Shared.Inkymed.Respirator;

public sealed partial class BrainRespiratorSystem
{
    [Dependency] private BodySystem _body = default!;

    [SubscribeLocalEvent]
    private void OnElectrocuted(Entity<BodyComponent> ent, ref ElectrocutedEvent args)
    {
        var shockdmg = args.ShockDamage.GetValueOrDefault() * args.SiemensCoefficient;
        if (shockdmg <= 0)
            return;

        var theloss = shockdmg / 100f;
        foreach (var brain in _body.GetOrgans<BrainComponent>((ent.Owner, ent.Comp)))
            _brain.SetAirSaturation(brain.Owner, brain.Comp, brain.Comp.AirSaturation - theloss);
    }
}
