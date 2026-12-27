using MonoMod;
using Quintessential;
using System.Collections.Generic;
using System.Linq;

[MonoModPatch("Molecule")]
class patch_Molecule : Molecule
{

    /// <summary>
    /// Returns `true` if a bond could be added, but doesn't actually add the bond.
    /// </summary>
    public bool CanAddBond(BondType type, HexIndex pos1, HexIndex pos2)
    {
        if (!type.validDistances.Contains(pos2 - pos1))
        {
            throw new OpusMagnumException($"Invalid distance between ends of BondType, '{type.Id}' can't connect to from {new HexIndex(0, 0)} to {pos2 - pos1}.");
        }

        Maybe<Bond> bondAt = GetBondAt(pos1, pos2);
        if (!bondAt.HasValue())
        {
            return true;
        }

        Bond bond2 = bondAt.GetValue();
        if (!bond2.GetBondTypes().All((BondType bondType) => bondType.CanOverlapBond(type)))
        {
            return false;
        }

        // NOTE: this could technically be overridden, by `AddTypeSafe` returning `false`.
        // But this is only relevant if mods do this, so ignoring for now.
        return true;
    }


}