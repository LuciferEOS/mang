// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Linq;
using Content.Medical.Common.Targeting;
using Content.Medical.Common.Traumas;
using Content.Medical.Shared.Traumas;
using Content.Medical.Shared.Wounds;
using Content.Shared.Body;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.DoAfter;
using Content.Shared.FixedPoint;
using Content.Shared.Medical;

namespace Content.IntegrationTests.Tests._Inky.Inkymed;

// weep weep vibecoded test alert
[TestFixture]
public sealed class FracturedLimbHealingTest : GameTest
{
    [TestCase("Brutepack")]
    [TestCase("MedicatedSuture")]
    public async Task TopicalHealsDamageOnFracturedArm(string prototype)
    {
        var map = await Pair.CreateTestMap();
        await Server.WaitPost(() =>
        {
            var patient = SEntMan.SpawnEntity("MobHuman", map.MapCoords);
            var topical = SEntMan.SpawnEntity(prototype, map.MapCoords);
            var arm = SEntMan.System<BodySystem>().GetOrgan(patient, "ArmLeft");
            Assert.That(arm.HasValue, Is.True);
            var limb = arm.Value;
            SEntMan.GetComponent<TargetingComponent>(patient).Target = TargetBodyPart.LeftArm;

            var damage = SEntMan.System<DamageableSystem>();
            damage.ChangeDamage(limb, new DamageSpecifier(SProtoMan.Index<DamageTypePrototype>("Blunt"), 8),
                ignoreResistances: true);
            var wound = SEntMan.System<WoundSystem>().GetWoundableWounds(limb).Single();
            var inflicter = SEntMan.GetComponent<TraumaInflicterComponent>(wound);
            var bone = SEntMan.GetComponent<BoneComponent>(limb);
            SEntMan.System<TraumaSystem>().ApplyBoneTrauma((limb, bone), (wound.Owner, inflicter), bone.IntegrityCap);
            Assert.That(bone.BoneSeverity, Is.EqualTo(BoneSeverity.Broken));
            Assert.That(damage.GetAllDamage(limb).GetTotal(), Is.GreaterThan(FixedPoint2.Zero));

            var treatment = new HealingDoAfterEvent();
            var args = new DoAfterArgs(SEntMan, patient, TimeSpan.Zero, treatment, patient, patient, topical);
            treatment.DoAfter = new Content.Shared.DoAfter.DoAfter(0, args, SGameTiming.CurTime);
            SEntMan.EventBus.RaiseLocalEvent(patient, treatment);

            Assert.That(treatment.Handled, Is.True);
            Assert.That(damage.GetAllDamage(limb).GetTotal(), Is.EqualTo(FixedPoint2.Zero));
            Assert.That(wound.Comp.WoundSeverityPoint, Is.EqualTo(FixedPoint2.Zero));
            Assert.That(bone.BoneSeverity, Is.EqualTo(BoneSeverity.Broken));
        });
    }
}
