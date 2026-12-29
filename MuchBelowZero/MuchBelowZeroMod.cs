using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Quintessential;
using SDL2;

namespace MuchBelowZero;

internal class MuchBelowZeroMod : QuintessentialMod, IDataMod
{
    public static MuchBelowZeroMod Instance { get; }
    public override string ModId => "much_below_zero";

    public override void Load() { }

    public PartType ThermalRadiatorType;

    public Identifier MuchBelowZeroFreezingModePermission;
    public Identifier ThermalRadiatorPermission;

    public static Texture background_base_vanilla;
    public static Texture background_base_icy;

    public static LightDirTextures board_hex_lighting_vanilla;
    public static LightDirTextures board_hex_lighting_icy;

    public Texture burner_icon;
    public Texture burner_icon_glow;

    public Texture[] glow_effect_textures;

    public Texture frozen_effect;
    public Texture frozen_arm_effect;

    public Sound freeze_failure_sound;
    public Sound melt_sound;

    public AtomType AncientAirType;
    public AtomType AncientEarthType;

    public override void LoadContent()
    {

        background_base_vanilla = Assets.textures.board.@base;
        background_base_icy = AssetLoaderHelper.LoadTexture("textures/much_below_zero/board/base_icy");

        Texture ice_symbol = AssetLoaderHelper.LoadTexture("textures/much_below_zero/ice_symbol");

        AtomType IceAtomType = new AtomType()
        {
            defaultName = "Ice",
            elementalName = new LocString() { Key = "much_below_zero.ice_atom_elemental_name" },
            name = new LocString() { Key = "much_below_zero.ice_atom_name" },
            symbol = ice_symbol, // TODO
            shadow = Assets.textures.atoms.elements.air_shadow,
            glassyTextures = new GlassyAtomTextures()
            {
                base1 = AssetLoaderHelper.LoadTexture("textures/much_below_zero/ice_base"),
                base2 = Assets.textures.atoms.elements.air_base2,
                fog = Assets.textures.transparent
            },
            isGlassy = true,
            Id = new Identifier("much_below_zero:ice")
        };
        this.AddAtomType(IceAtomType, "ice");

        Texture ancient_air_symbol = AssetLoaderHelper.LoadTexture("textures/much_below_zero/ancient_air_symbol");
        Texture ancient_air_base = AssetLoaderHelper.LoadTexture("textures/much_below_zero/ancient_air_base");
        AncientAirType = new AtomType()
        {
            defaultName = "Ancience Air",
            elementalName = new LocString() { Key = "much_below_zero.ancient_air_atom_elemental_name" },
            name = new LocString() { Key = "much_below_zero.ancient_air_atom_name" },
            symbol = ancient_air_symbol,
            shadow = Assets.textures.atoms.elements.air_shadow,
            glassyTextures = new GlassyAtomTextures()
            {
                base1 = ancient_air_base,
                base2 = Assets.textures.atoms.elements.air_base2,
                fog = Assets.textures.transparent
            },
            isGlassy = true,
            Id = new Identifier("much_below_zero:ancient_air")
        };
        this.AddAtomType(AncientAirType, "ancient_air");
        // AtomTag.AtomTags["om:calcifiable"].Add(AncientAirType.Id);


        Texture ancient_earth_symbol = AssetLoaderHelper.LoadTexture("textures/much_below_zero/ancient_earth_symbol");
        Texture ancient_earth_base = AssetLoaderHelper.LoadTexture("textures/much_below_zero/ancient_earth_base");
        AncientEarthType = new AtomType()
        {
            defaultName = "Ancience Earth",
            elementalName = new LocString() { Key = "much_below_zero.ancient_earth_atom_elemental_name" },
            name = new LocString() { Key = "much_below_zero.ancient_earth_atom_name" },
            symbol = ancient_earth_symbol,
            shadow = Assets.textures.atoms.elements.earth_shadow,
            glassyTextures = new GlassyAtomTextures()
            {
                base1 = ancient_earth_base,
                base2 = Assets.textures.transparent,
                fog = Assets.textures.transparent
            },
            isGlassy = true,
            Id = new Identifier("much_below_zero:ancient_earth")
        };
        this.AddAtomType(AncientEarthType, "ancient_earth");


        this.AddRecipe(new GlyphRecipe(MuchBelowZeroMod.AncientDuplication), "much_below_zero:ancient_duplication", "om:duplication");

        // AtomTag.AtomTags["om:calcifiable"].Add(AncientEarthType.Id);

        frozen_effect = AssetLoaderHelper.LoadTexture("textures/much_below_zero/frozen_effect");
        frozen_arm_effect = AssetLoaderHelper.LoadTexture("textures/much_below_zero/frozen_effect_narrow");

        string full_freeze_failure_sound_path = System.IO.Path.Combine(Instance.Meta.PathToDirectory, $"Content/sounds/much_below_zero/freeze_failure_sound");
        freeze_failure_sound = AssetLoaderHelper.LoadSound(full_freeze_failure_sound_path);

        string full_melt_sound_path = System.IO.Path.Combine(Instance.Meta.PathToDirectory, $"Content/sounds/much_below_zero/melt_sound");
        melt_sound = AssetLoaderHelper.LoadSound(full_melt_sound_path);

        board_hex_lighting_vanilla = Assets.textures.board.hex_tile_lighting;
        // board_hex_lighting_vanilla =Assets.textures.board.hex_tile_lighting;
        board_hex_lighting_icy = new LightDirTextures(
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/board/alpha_right"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/board/alpha_left"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/board/alpha_below"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/board/alpha_above")
        );

        glow_effect_textures = [
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/heat_glow/glow1"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/heat_glow/glow2"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/heat_glow/glow3"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/heat_glow/glow4"),
        ];

        this.AddPuzzlePermission("cold");
        MuchBelowZeroFreezingModePermission = "much_below_zero:cold";

        this.AddPuzzlePermission("thermal_radiator");
        ThermalRadiatorPermission = "much_below_zero:thermal_radiator";

        PartRendererDelegate render_thermal_radiator = (part, pos, editor, renderer) =>
             {
                 // Fire fuel slot
                 renderer.RenderBase(Assets.textures.parts.socket, new Vector2(Assets.textures.parts.socket.GetWidth() / 2, Assets.textures.parts.socket.GetHeight() / 2) - HexGrid.standardGrid.ToPixelCoords(new HexIndex(0, 0)));
                 renderer.RenderRotating(Assets.textures.parts.output_shadow, new HexIndex(0, 0), new Vector2(0, 0));
                 renderer.RenderUpright(Assets.textures.atoms.elements.fire_symbol, new HexIndex(0, 0), new Vector2(0, 0));
             };


        burner_icon = AssetLoaderHelper.LoadTexture("textures/much_below_zero/burner_icon");
        burner_icon_glow = AssetLoaderHelper.LoadTexture("textures/much_below_zero/burner_icon_glow");

        ThermalRadiatorType = new PartType()
        {
            // name = "beacon",
            // description = base_bonder.description,
            cost = 20,
            layer = PartTypeLayer.Bottom,
            isProgrammable = false,
            isGripper = false,
            isFullHexCover = true,
            glyphHexes = [new HexIndex(0, 0)],
            isInput = false,
            isTrack = false,
            isConduit = false,
            isSubpart = false,
            canRotateInEditor = true,
            iconTexture = burner_icon,
            iconHoverTexture = burner_icon_glow,
            // glowTexture = Assets.textures.parts.,
            // strokeTexture = base_bonder.strokeTexture,
            // permissionCategory = base_bonder.permissionCategory,
            isUnique = false,
            isStdOutput = false,
            isRepOutput = false,
            CustomPermissionCheck = perms => perms.Contains(this.ThermalRadiatorPermission),
            // CustomPermissionCheck = base_bonder.CustomPermissionCheck,
            IsForced = false,
            isArmLike = false,
            isWheelLike = false,
        };

        // PartRenderers
        this.AddPartType(ThermalRadiatorType, "thermal_radiator", render_thermal_radiator);
        PartCycleDelegate.RecipeCallDelegate cold_bonder_cycle = (Sim sim, Part part, PartSimState simState, Quintessential.GlyphRecipe recipe, bool isCycleStart) =>
        {
            return false;
        };
        QApi.BindGlyphCycle(ThermalRadiatorType, new(PartCycleDelegate.PartCycleExecutionType.Normal, cold_bonder_cycle));
        QApi.AddPartTypeToPanel(ThermalRadiatorType, true);

        // We use the `much_below_zero:fuel` component to mark burners that activated this cycle.
        // Therefore, we have to clear it at the start of each new cycle.
        QApi.AddCycleEvent(new CycleEvent(CycleEvent.CycleEventExecutionType.First, new CycleEvent.CycleEventDelegate((sim, c) =>
        {
            foreach (KeyValuePair<Part, PartSimState> s in sim.simulationDict)
            {
                if (s.Key.HasComponent("much_below_zero:fuel"))
                {
                    s.Key.RemoveComponent("much_below_zero:fuel");
                }
            }
        })));

        QApi.AddCycleEvent(new CycleEvent(CycleEvent.CycleEventExecutionType.AfterInstructions, new CycleEvent.CycleEventDelegate((sim, ev) =>
        {

            foreach (KeyValuePair<Part, PartSimState> arm_part in sim.simulationDict)
            {
                if (arm_part.Value.HasComponent("much_below_zero:frozen"))
                {
                    continue;
                }
                foreach (Part sub_part in arm_part.Key.subparts)
                {
                    PartSimState sub_part_state = sim.simulationDict.GetOrNone(sub_part).GetValue();
                    if (sub_part_state.heldMolecule.HasValue() && sub_part.GetType().isGripper)
                    {
                        Maybe<AtomReference> held_atom = sim.FindAtom(sub_part_state.oldPosition);
                        if (held_atom.HasValue() && held_atom.GetValue().atomType == IceAtomType)
                        {
                            arm_part.Value.hasHalted = true;
                            arm_part.Value.AddComponent(new FrozenComponent());
                            ((patch_Sim)(object)sim).PlaySound(freeze_failure_sound);
                            break;
                        }
                    }
                }

            }
        })));

        QApi.AddCycleEvent(new CycleEvent(CycleEvent.CycleEventExecutionType.AfterLateGlyphs, new CycleEvent.CycleEventDelegate((sim, ev) =>
        {

            // First, fire atoms melt ice.
            HashSet<HexIndex> will_melt = new HashSet<HexIndex>();
            foreach (Molecule mol in sim.molecules)
            {
                foreach (KeyValuePair<HexIndex, Atom> atom in mol.GetAtoms())
                {
                    if (atom.Value.atomType == AtomTypes.fire)
                    {
                        foreach (HexIndex neighbor in HexIndex.EnumerateRing(atom.Key, 1))
                        {
                            will_melt.Add(neighbor);
                        }
                    }
                }
            }

            bool did_melt = false;
            // Melt ice atoms which were originally next to fire.
            foreach (Molecule mol in sim.molecules)
            {
                foreach (KeyValuePair<HexIndex, Atom> atom in mol.GetAtoms())
                {
                    if (atom.Value.atomType == IceAtomType && will_melt.Contains(atom.Key))
                    {
                        did_melt = true;
                        mol.ReplaceAtom(AtomTypes.water, atom.Key);
                        atom.Value.transmutationEffect = new TransmutationEffect(
                            sim.solutionEditor,
                            TransmutationEffectRenderMode.AsEffect,
                            atom.Value.atomType,
                            Assets.textures.atoms.projection_effect,
                            7.5f,
                            7
                        );
                    }
                }
            }

            if (did_melt)
            {
                ((patch_Sim)(object)sim).PlaySound(melt_sound);
            }



            Dictionary<HexIndex, List<HexIndex>> will_freeze_from = new Dictionary<HexIndex, List<HexIndex>>();

            foreach (Molecule mol in sim.molecules)
            {
                foreach (KeyValuePair<HexIndex, Atom> atom in mol.GetAtoms())
                {
                    if (atom.Value.atomType == IceAtomType)
                    {
                        foreach (HexIndex neighbor in HexIndex.EnumerateRing(atom.Key, 1))
                        {
                            List<HexIndex> freeze_source_list = will_freeze_from.GetOrInsert(neighbor, new List<HexIndex>());
                            freeze_source_list.Add(atom.Key);
                        }
                    }
                }
            }


            bool did_freeze = false;
            foreach (KeyValuePair<HexIndex, List<HexIndex>> neighbor in will_freeze_from)
            {
                if (will_melt.Contains(neighbor.Key))
                {
                    // Can't freeze if it's next to fire.
                    continue;
                }
                Maybe<AtomReference> atom_ref = sim.FindAtom(neighbor.Key);
                if (atom_ref.HasValue() && atom_ref.GetValue().atomType == AtomTypes.water)
                {
                    // Freeze it!
                    atom_ref.GetValue().molecule.ReplaceAtom(IceAtomType, neighbor.Key);
                    // Bond to the original ice neighbors.

                    Molecule water_molecule = atom_ref.GetValue().molecule;

                    foreach (HexIndex bond_to in neighbor.Value)
                    {
                        Maybe<AtomReference> ice = sim.FindAtom(bond_to);
                        if (ice.HasValue())
                        {
                            if (ice.GetValue().molecule != water_molecule)
                            {
                                // Merge them together.
                                sim.molecules.Remove(ice.GetValue().molecule);
                                sim.molecules.Remove(water_molecule);
                                water_molecule = water_molecule.MergeWith(ice.GetValue().molecule);
                                sim.molecules.Add(water_molecule);
                            }

                            BondEffect bond_effect = new BondEffect(sim.solutionEditor, Assets.textures.bonds.bond, 60f, new Vector2());
                            if (water_molecule.AddBond(BondTypes.standard, ice.GetValue().pos, atom_ref.GetValue().pos, bond_effect))
                            {
                                // Play bond animation and sound
                                ((patch_Sim)sim).PlaySound(Assets.sounds.glyph_bonding);
                            }
                            else
                            {
                                Maybe<Bond> existing_bond = water_molecule.GetBondAt(ice.GetValue().pos, atom_ref.GetValue().pos);
                                if (existing_bond.HasValue())
                                {
                                    // Even if a bond already existed, add an effect to highlight the atom changing.
                                    existing_bond.GetValue().effects.Add(bond_effect);
                                }
                            }

                        }
                    }


                    atom_ref.GetValue().atom.transmutationEffect = new TransmutationEffect(
                        sim.solutionEditor,
                        TransmutationEffectRenderMode.AsEffect,
                        atom_ref.GetValue().atomType,
                        Assets.textures.atoms.projection_effect,
                        7.5f,
                        7
                    );


                    did_freeze = true;
                }
            }

            if (did_freeze)
            {
                ((patch_Sim)(object)sim).PlaySound(freeze_failure_sound);
            }

            // Decay any ancient atoms not adjacent to ice.
            HashSet<HexIndex> still_cold = new HashSet<HexIndex>();
            foreach (Molecule mol in sim.molecules)
            {
                foreach (KeyValuePair<HexIndex, Atom> atom in mol.GetAtoms())
                {
                    if (atom.Value.atomType == IceAtomType)
                    {
                        foreach (HexIndex neighbor in atom.Key.GetHexesAtDistance(1))
                        {
                            still_cold.Add(neighbor);
                        }
                    }
                }
            }
            foreach (Molecule mol in sim.molecules)
            {
                foreach (KeyValuePair<HexIndex, Atom> atom in mol.GetAtoms())
                {
                    if (atom.Value.atomType == AncientAirType && !still_cold.Contains(atom.Key))
                    {
                        mol.ReplaceAtom(AtomTypes.air, atom.Key);
                        atom.Value.transmutationEffect = new TransmutationEffect(
                            sim.solutionEditor,
                            TransmutationEffectRenderMode.AsEffect,
                            atom.Value.atomType,
                            Assets.textures.atoms.projection_effect,
                            7.5f,
                            7
                        );
                    }
                    if (atom.Value.atomType == AncientEarthType && !still_cold.Contains(atom.Key))
                    {
                        mol.ReplaceAtom(AtomTypes.earth, atom.Key);
                        atom.Value.transmutationEffect = new TransmutationEffect(
                            sim.solutionEditor,
                            TransmutationEffectRenderMode.AsEffect,
                            atom.Value.atomType,
                            Assets.textures.atoms.projection_effect,
                            7.5f,
                            7
                        );
                    }
                }
            }

        })));


        QApi.AddPartTypesRenderer(this, new PartRendererDelegate((part, at, editor, render) =>
        {
            PartSimState state = editor.GetSimulation().GetSimState(part);
            if (!state.HasComponent("much_below_zero:frozen"))
            {
                return;
            }
            // Render this part as frozen
            render.RenderBase(frozen_effect, frozen_effect.GetHalfSize());

            int number_arms = part.subparts.Count();

            if (number_arms >= 1)
            {
                float rotate_angle = 6.29f / (float)number_arms;

                for (int angle = 0; angle < number_arms; angle++)
                {
                    for (int i = 1; i < state.length; i++)
                    {
                        render.RenderBaseModular(frozen_arm_effect, Vector2.Zero, new HexIndex(i, 0), (float)angle * rotate_angle);
                    }
                }
            }
        }), new Predicate<Part>(part => true));


        // Load portraits for the campaign
        Log.Info("[MuchBelowZero] Adding portraits");
        Portraits.portraits.Add("Bob", new Portrait(
            Translations.Translate("much_below_zero.characters.bob"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/portraits/bob_large") /* Cutscene Portrait */,
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/portraits/bob_small") /* Level Dialog Portrait */,
            Color.FromHex(0x66ffdd),
            isLeftSide: true
        ));
        Portraits.portraits.Add("Alice", new Portrait(
            Translations.Translate("much_below_zero.characters.alice"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/portraits/alice_large") /* Cutscene Portrait */,
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/portraits/alice_small") /* Story Lore Portrait */,
            Color.FromHex(0xffaa55),
            isLeftSide: false
        ));
        Portraits.portraits.Add("Susan", new Portrait(
            Translations.Translate("much_below_zero.characters.susan"),
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/portraits/susan_large") /* Cutscene Portrait */,
            AssetLoaderHelper.LoadTexture("textures/much_below_zero/portraits/susan_small") /* Story Lore Portrait */,
            Color.FromHex(0xccbb99),
            isLeftSide: false
        ));

  
    }
    public override void LoadCompatContent() { }
    public override void FinaliseContent()
    {
        background_base_vanilla = Assets.textures.board.@base;
    }

    public override void PostLoad()
    {
        Campaign campaign_self = null;
        string campaign_title = "Much Below Zero";
        foreach (Campaign campaign in QuintessentialLoader.AllCampaigns)
        {
            Log.Debug("Checking for campaign.QuintTitle == \"" + campaign_title + "\"...");
            if (campaign.QuintTitle == campaign_title)
            {
                campaign_self = campaign;
                break;
            }
        }
        Log.Debug("found? " + (campaign_self != null).ToString());
    }

    public override void Unload() { }

    public static bool TryConsumeFuel(Sim sim, Part part)
    {
        // Look for burners in every hex adjacent to the part.
        // Consume fuel from each of those burners.
        // If at least one of them consumed fuel this cycle, then return `true`, indicating that
        // the current part is allowed to activate.

        bool found_fuel = false;
        // Must find an adjacent fuel to consume.

        HashSet<HexIndex> fuel_sources = new HashSet<HexIndex>();

        foreach (HexIndex part_hex in part.GetType().glyphHexes)
        {
            foreach (HexIndex neighbor in part_hex.GetHexesAtDistance(1))
            {
                sim.GetPartsAt(part, neighbor, out List<KeyValuePair<Part, PartSimState>> parts);
                foreach (KeyValuePair<Part, PartSimState> fuel_part in parts)
                {
                    if (fuel_part.Key.GetType() == MuchBelowZeroMod.Instance.ThermalRadiatorType)
                    {
                        // Burn fuel!
                        if (fuel_part.Key.HasComponent(new Identifier("much_below_zero:fuel")))
                        {
                            // This burner was already activated (probably by a different part) this cycle.
                            // This counts to activate the current component.
                            fuel_sources.Add(fuel_part.Key.GetHexPos());
                            found_fuel = true;
                        }
                        else
                        {
                            Maybe<AtomReference> atom_to_burn = sim.FindAtom(fuel_part.Value.newPosition);
                            if (atom_to_burn.HasValue() && atom_to_burn.GetValue().atomType == AtomTypes.fire && atom_to_burn.GetValue().molecule.GetAtoms().Count() == 1 && !atom_to_burn.GetValue().isHeldByArm)
                            {
                                sim.molecules.Remove(atom_to_burn.GetValue().molecule);
                                fuel_part.Key.AddComponent(new FuelComponent());
                                sim.solutionEditor.glyphEffects.Add(
                                    new GlyphEffect(
                                        sim.solutionEditor,
                                        EffectTimescaleType.RealTime,
                                        HexGrid.standardGrid.ToPixelCoords(atom_to_burn.GetValue().pos),
                                        Assets.textures.parts.disposal_smoke,
                                        75f,
                                        new Vector2(-362 / 2 + 35, -47),
                                        0.0f
                                    )
                                );
                                sim.solutionEditor.glyphEffects.Add(
                                    new GlyphEffect(
                                        sim.solutionEditor,
                                        EffectTimescaleType.RealTime,
                                        HexGrid.standardGrid.ToPixelCoords(atom_to_burn.GetValue().pos),
                                        Assets.textures.parts.disposal_flash,
                                        75f,
                                        new Vector2(-362 / 2 + 80, 0),
                                        0.0f
                                    )
                                );

                                sim.solutionEditor.glyphEffects.Add(
                                    new GlyphEffect(
                                        sim.solutionEditor,
                                        EffectTimescaleType.RealTime,
                                        HexGrid.standardGrid.ToPixelCoords(atom_to_burn.GetValue().pos),
                                        MuchBelowZeroMod.Instance.glow_effect_textures,
                                        8f,
                                        new Vector2(0, 0),
                                        0f
                                    )
                                );

                                fuel_sources.Add(fuel_part.Key.GetHexPos());
                                found_fuel = true;
                            }
                        }
                    }
                }
            }
        }


        if (found_fuel)
        {
            foreach (HexIndex part_hex in part.GetType().glyphHexes)
            {
                HexIndex world_pos = part.GlobalPosFromLocal(part_hex);
                sim.solutionEditor.glyphEffects.Add(
                    new GlyphEffect(
                        sim.solutionEditor,
                        EffectTimescaleType.RealTime,
                        HexGrid.standardGrid.ToPixelCoords(world_pos),
                        MuchBelowZeroMod.Instance.glow_effect_textures,
                        12f,
                        new Vector2(0, 0),
                        0f
                    )
                );
            }
        }




        return found_fuel;
    }

    public static bool AncientDuplication(Sim sim, Part part)
    {
        if (!sim.GetAtomReference(part, new HexIndex(0, 0), true, out var duplicated))
        {
            return false;
        }
        if (duplicated.atomType != MuchBelowZeroMod.Instance.AncientAirType && duplicated.atomType != MuchBelowZeroMod.Instance.AncientEarthType)
        {
            return false;
        }
        if (!sim.GetAtomReference(part, new HexIndex(1, 0), false, out var overwritten))
        {
            return false;
        }
        if (overwritten.atomType != AtomTypes.salt)
        {
            return false;
        }

        sim.RecipeInputs.Add(new HexIndex(0, 0), duplicated);
        sim.RecipeInputs.Add(new HexIndex(1, 0), overwritten);
        sim.RecipeOutputs.Add(new HexIndex(1, 0), duplicated.atomType == MuchBelowZeroMod.Instance.AncientAirType ? AtomTypes.air : AtomTypes.earth);

        return true;
    }
}
