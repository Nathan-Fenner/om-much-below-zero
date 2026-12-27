using System;
using System.Linq;
using MonoMod;
using Quintessential;

[MonoModPatch("Quintessential.Internal.VanillaRecipes")]
static class patch_VanillaRecipes
{

    public static bool patch_BasicCalcification(Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(0, 0), false, out var calcified) ||
            !AtomTag.AtomTags["om:calcifiable"].HasAtom(calcified)) return false;

        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(0, 0), calcified);
        sim.RecipeOutputs.Add(new HexIndex(0, 0), AtomTypes.salt);
        return true;
    }

    public static bool patch_BasicDuplication(Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(0, 0), true, out var duplicated) ||
            !AtomTag.AtomTags["om:duplicatable"].HasAtom(duplicated) ||
            !sim.GetAtomReference(part, new HexIndex(1, 0), false, out var overwritten) ||
            overwritten.atomType != AtomTypes.salt) return false;

        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(0, 0), duplicated);
        sim.RecipeInputs.Add(new HexIndex(1, 0), overwritten);
        return true;
    }


    public static bool patch_BasicProjection(Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(1, 0), false, out var projected) ||
            !AtomTag.AtomTags["om:$successor_proj"].HasAtom(projected, out var result) ||
            !sim.GetAtomReference(part, new HexIndex(0, 0), false, out var consumed) ||
            consumed.isHeldByArm || consumed.inMultiAtomMolecule || consumed.atomType != AtomTypes.quicksilver) return false;

        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(1, 0), projected);
        sim.RecipeInputs.Add(new HexIndex(0, 0), consumed);
        sim.RecipeOutputs.Add(new HexIndex(0, 0), AtomTypes.GetByID(result.Value));
        return true;
    }

    public static bool patch_BasicPurification(Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(0, 0), false, out var purified0) ||
            purified0.inMultiAtomMolecule || purified0.isHeldByArm ||
            !AtomTag.AtomTags["om:$successor_purif"].HasAtom(purified0, out var result) ||
            !sim.GetAtomReference(part, new HexIndex(1, 0), false, out var purified1) ||
            purified1.inMultiAtomMolecule || purified1.isHeldByArm ||
            purified0.atomType != purified1.atomType ||
            sim.HasAtomAt(part, new HexIndex(0, 1), false)) return false;

        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }


        sim.RecipeInputs.Add(new HexIndex(0, 0), purified0);
        sim.RecipeInputs.Add(new HexIndex(1, 0), purified1);
        sim.RecipeOutputs.Add(new HexIndex(0, 1), AtomTypes.GetByID(result.Value));
        return true;
    }


    public static bool patch_BasicDivision(patch_Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(0, 0), false, out var dividend) ||
            dividend.inMultiAtomMolecule || dividend.isHeldByArm ||
            !AtomTag.AtomTags["om:$division_upper"].HasAtom(dividend, out var upper) ||
            !AtomTag.AtomTags["om:$division_lower"].HasAtom(dividend, out var lower) ||
            sim.HasAtomAt(part, new HexIndex(-1, 0), false) ||
            sim.HasAtomAt(part, new HexIndex(1, 0), false)) return false;



        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(0, 0), dividend);
        sim.RecipeOutputs.Add(new HexIndex(-1, 0), AtomTypes.GetByID(upper.Value));
        sim.RecipeOutputs.Add(new HexIndex(1, 0), AtomTypes.GetByID(lower.Value));
        return true;
    }
    public static bool patch_BasicProliferation(patch_Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(-1, 1), true, out var prolified) ||
            !AtomTag.AtomTags["om:proliferatable"].HasAtom(prolified) ||
            !sim.GetAtomReference(part, new HexIndex(1, 1), false, out var consumed) ||
            sim.HasAtomAt(part, new HexIndex(1, -1), false) ||
            consumed.atomType != AtomTypes.quicksilver ||
            consumed.inMultiAtomMolecule || consumed.isHeldByArm) return false;


        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(-1, 1), prolified);
        sim.RecipeInputs.Add(new HexIndex(1, 1), consumed);
        return true;
    }


    public static bool patch_BasicAnimismus(patch_Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(0, 0), false, out var consumed0) ||
            consumed0.atomType != AtomTypes.salt ||
            consumed0.inMultiAtomMolecule || consumed0.isHeldByArm ||
            !sim.GetAtomReference(part, new HexIndex(1, 0), false, out var consumed1) ||
            consumed1.atomType != AtomTypes.salt ||
            consumed1.inMultiAtomMolecule || consumed1.isHeldByArm ||
            sim.HasAtomAt(part, new HexIndex(0, 1), false) ||
            sim.HasAtomAt(part, new HexIndex(1, -1), false)) return false;


        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(0, 0), consumed0);
        sim.RecipeInputs.Add(new HexIndex(1, 0), consumed1);
        sim.RecipeOutputs.Add(new HexIndex(0, 1), AtomTypes.vitae);
        sim.RecipeOutputs.Add(new HexIndex(1, -1), AtomTypes.mors);
        return true;
    }

    public static bool patch_BasicUnification(patch_Sim sim, Part part)
    {
        var cardinals = new AtomReference[4];
        if (!sim.GetAtomReference(part, new HexIndex(-1, 1), false, out cardinals[0]) ||
            cardinals[0].inMultiAtomMolecule || cardinals[0].isHeldByArm ||
            !sim.GetAtomReference(part, new HexIndex(0, 1), false, out cardinals[1]) ||
            cardinals[1].inMultiAtomMolecule || cardinals[1].isHeldByArm ||
            !sim.GetAtomReference(part, new HexIndex(0, -1), false, out cardinals[2]) ||
            cardinals[2].inMultiAtomMolecule || cardinals[2].isHeldByArm ||
            !sim.GetAtomReference(part, new HexIndex(1, -1), false, out cardinals[3]) ||
            cardinals[3].inMultiAtomMolecule || cardinals[3].isHeldByArm ||
            sim.HasAtomAt(part, new HexIndex(0, 0), false) ||
            cardinals.Count(atom => atom.atomType == AtomTypes.fire) != 1 ||
            cardinals.Count(atom => atom.atomType == AtomTypes.water) != 1 ||
            cardinals.Count(atom => atom.atomType == AtomTypes.earth) != 1 ||
            cardinals.Count(atom => atom.atomType == AtomTypes.air) != 1) return false;


        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(-1, 1), cardinals[0]);
        sim.RecipeInputs.Add(new HexIndex(0, 1), cardinals[1]);
        sim.RecipeInputs.Add(new HexIndex(0, -1), cardinals[2]);
        sim.RecipeInputs.Add(new HexIndex(1, -1), cardinals[3]);
        sim.RecipeOutputs.Add(new HexIndex(0, 0), AtomTypes.quintessence);
        return true;
    }
    public static bool patch_BasicDispersion(patch_Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(0, 0), false, out var prismatic) ||
            prismatic.inMultiAtomMolecule || prismatic.isHeldByArm ||
            prismatic.atomType != AtomTypes.quintessence ||
            sim.HasAtomAt(part, new HexIndex(-1, 0), false) ||
            sim.HasAtomAt(part, new HexIndex(0, -1), false) ||
            sim.HasAtomAt(part, new HexIndex(1, -1), false) ||
            sim.HasAtomAt(part, new HexIndex(1, 0), false)) return false;


        if (!((patch_Sim)(object)sim).CanRunPart(part))
        {
            // Skip running the part due to lack of fuel.
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(0, 0), prismatic);
        sim.RecipeOutputs.Add(new HexIndex(-1, 0), AtomTypes.air);
        sim.RecipeOutputs.Add(new HexIndex(0, -1), AtomTypes.fire);
        sim.RecipeOutputs.Add(new HexIndex(1, -1), AtomTypes.water);
        sim.RecipeOutputs.Add(new HexIndex(1, 0), AtomTypes.earth);
        return true;
    }
}