using MonoMod;
using Quintessential;
using System.Collections.Generic;
using System.Linq;

[MonoModPatch("Sim")]
class patch_Sim : Sim
{
    [MonoModIgnore]
    public extern void orig_HandleCycleBonder(Part part, PartSimState partSimState);


    [MonoModIgnore]
    private extern void PlaySound(Sound sound);

    public void PublicPlaySound(Sound sound)
    {
        this.PlaySound(sound);
    }



    public bool CanRunPart(Part part)
    {
        Puzzle puzzle = GetSolution().GetPuzzle();

        if (puzzle.CustomPermissions != null && puzzle.CustomPermissions.Contains(MuchBelowZero.MuchBelowZeroMod.Instance.MuchBelowZeroFreezingModePermission))
        {
            if (!MuchBelowZero.MuchBelowZeroMod.TryConsumeFuel(this, part))
            {
                return false;
            }
        }
        return true;

    }



    private void HandleCycleBonder(Part part, PartSimState partSimState)
    {
        bool canRun = false;
        foreach (var bonder in part.GetType().bonders)
        {
            var bonderInfo = (BonderInfo)(object)bonder;
            if (GetAtomReference(part, bonderInfo.hexPos1, false, out AtomReference atomReference1) &&
                bonderInfo.IsBondable(atomReference1.atomType) &&
                GetAtomReference(part, bonderInfo.hexPos2, false, out AtomReference atomReference2) &&
                bonderInfo.IsBondable(atomReference2.atomType)
            )
            {
                HexIndex pos1 = part.GlobalPosFromLocal(bonderInfo.hexPos1);
                HexIndex pos2 = part.GlobalPosFromLocal(bonderInfo.hexPos2);
                if (bonderInfo.isUnbond)
                {
                    if (atomReference1.molecule == atomReference2.molecule)
                    {
                        Molecule moleculeP = (Molecule)(object)atomReference1.molecule;
                        Maybe<Bond> targeted = moleculeP.GetBondAt(pos1, pos2);
                        if (targeted.HasValue())
                        {
                            Bond bond = (Bond)(object)targeted.GetValue();
                            bool wasRemoved = false;
                            List<BondType> removedTypes = [];
                            foreach (var bondType in bonderInfo.bondTypes)
                            {
                                if (bond.GetBondTypes().Contains(bondType))
                                {
                                    if (!canRun)
                                    {
                                        if (CanRunPart(part))
                                        {
                                            canRun = true;
                                        }
                                        else
                                        {
                                            return;
                                        }
                                    }
                                    wasRemoved = true;
                                    moleculeP.RemoveBond(bondType, pos1, pos2);
                                    removedTypes.Add(bondType);
                                }
                            }
                            if (wasRemoved)
                            {
                                Vector2 center = Utils.InterpolateVect(HexGrid.standardGrid.ToPixelCoords(pos1), HexGrid.standardGrid.ToPixelCoords(pos2), 0.5f);
                                foreach (var type in removedTypes)
                                {
                                    Texture[] anim = type.unbondAnim;
                                    solutionEditor.glyphEffects.Add(new GlyphEffect(solutionEditor, EffectTimescaleType.RealTime, center, anim, 75f, new Vector2(1.5f, -5f), HexGrid.standardGrid.ToPixelCoords(pos2 - pos1).Angle()));
                                    PlaySound(Assets.sounds.glyph_unbonding);
                                    partSimState.wasActivated = true;
                                }
                            }
                        }
                    }
                }
                else
                {
                    Molecule molecule1 = atomReference1.molecule;
                    if (atomReference1.molecule != atomReference2.molecule)
                    {
                        if (!canRun)
                        {
                            if (CanRunPart(part))
                            {
                                canRun = true;
                            }
                            else
                            {
                                return;
                            }
                        }
                        molecules.Remove(atomReference1.molecule);
                        molecules.Remove(atomReference2.molecule);
                        molecule1 = molecule1.MergeWith(atomReference2.molecule);
                        molecules.Add(molecule1);
                    }
                    foreach (var bondType in bonderInfo.bondTypes)
                    {

                        // Note - change of logic. First we check if it's possible to add a bond, and then we try to do it.
                        // This extra phase is important! Otherwise we consume fuel in cases where it's not needed because
                        // there's no work to do.
                        if (!((patch_Molecule)(object)molecule1).CanAddBond(bondType, pos1, pos2))
                        {
                            // Don't consume fuel if the bond can't be added.
                            continue;
                        }

                        if (!canRun)
                        {
                            if (CanRunPart(part))
                            {
                                canRun = true;
                            }
                            else
                            {
                                return;
                            }
                        }

                        BondTexture bondTexture = bondType.bondTexture;
                        BondEffect bondEffect = new(solutionEditor, bondTexture.bondAnim, 60f, bondTexture.textureOffset);
                        if (((Molecule)(object)molecule1).AddBond(bondType, pos1, pos2, bondEffect))
                        {

                            Vector2 center = Utils.InterpolateVect(HexGrid.standardGrid.ToPixelCoords(pos1), HexGrid.standardGrid.ToPixelCoords(pos2), 0.5f);
                            solutionEditor.glyphEffects.Add(new GlyphEffect(solutionEditor, EffectTimescaleType.RealTime, center, bondTexture.glyphAnim, 30f, Vector2.Zero, HexGrid.standardGrid.ToPixelCoords(pos2 - pos1).Angle()));
                            PlaySound(bondTexture.bondSound);
                            partSimState.wasActivated = true;
                        }
                    }
                }
            }
        }
    }
}