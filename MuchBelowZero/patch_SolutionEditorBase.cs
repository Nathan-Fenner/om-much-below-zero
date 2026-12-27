using MonoMod;
using System.Collections.Generic;

[MonoModPatch("SolutionEditorBase")]
class patch_SolutionEditorBase
{


    [MonoModIgnore]
    public extern Solution GetSolution();

    [MonoModIgnore]
    public extern void orig_RenderSolution(Vector2 boardOffset, Bounds2 backgroundBounds, Bounds2 visibleBounds, bool renderProgrammablePartIndices, Maybe<List<Molecule>> ghostMolecules, bool recordedSolutionVialTextures);

    public void patch_RenderSolution(Vector2 boardOffset, Bounds2 backgroundBounds, Bounds2 visibleBounds, bool renderProgrammablePartIndices, Maybe<List<Molecule>> ghostMolecules, bool recordedSolutionVialTextures)
    {

        Solution solution = GetSolution();
        Puzzle puzzle = solution.GetPuzzle();

        if (puzzle.CustomPermissions != null && puzzle.CustomPermissions.Contains(MuchBelowZero.MuchBelowZeroMod.Instance.MuchBelowZeroFreezingModePermission))
        {
            Assets.textures.board.@base = MuchBelowZero.MuchBelowZeroMod.background_base_icy;
            Assets.textures.board.hex_tile_lighting = MuchBelowZero.MuchBelowZeroMod.board_hex_lighting_icy;
        }
        else
        {
            Assets.textures.board.@base = MuchBelowZero.MuchBelowZeroMod.background_base_vanilla;
            Assets.textures.board.hex_tile_lighting = MuchBelowZero.MuchBelowZeroMod.board_hex_lighting_vanilla;
        }

        orig_RenderSolution(boardOffset, backgroundBounds, visibleBounds, renderProgrammablePartIndices, ghostMolecules, recordedSolutionVialTextures);
    }
}