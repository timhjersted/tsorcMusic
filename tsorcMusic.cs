using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
//using tsorcRevamp;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.UI.Chat;

namespace tsorcMusic
{
    public class tsorcMusic : Mod
    {
        public static tsorcMusic instance;

        public tsorcMusic()
        {
            instance = this;
            MusicAutoloadingEnabled = true;
        }

        public static readonly Dictionary<int, string> RegisteredTracks = new Dictionary<int, string>();

        public static string GetTrackName(int slot)
        {
            if (RegisteredTracks.TryGetValue(slot, out string name))
            {
                return name;
            }
            return $"Vanilla/External ({slot})";
        }

        public override string Name => "tsorcMusic";

        public override void Unload()
        {
            RegisteredTracks.Clear();
            tsorcMusicScene.ClearCaches();
            instance = null;
        }

        public override void PostSetupContent()
        {           
            RegisteredTracks.Clear();
            Type menuLoaderType = typeof(MenuLoader);
            FieldInfo menuListInfo = menuLoaderType.GetField("menus", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

            System.Collections.Generic.List<ModMenu> modMenuList = (System.Collections.Generic.List < ModMenu > )menuListInfo.GetValue(null);

            //Only forcibly set the menu to ours if ours is the only menu loaded, to avoid conflicts (and the wrath of the TML team)
            if (modMenuList.Count == 4 && modMenuList[3].Name == "The Story of Red Cloud")
            {
                FieldInfo LastSelectedModMenuInfo = menuLoaderType.GetField("LastSelectedModMenu", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                LastSelectedModMenuInfo.SetValue(null, modMenuList[3].FullName);
            }

            string[] trackNames = new string[]
            {
                "VillageDay", "Night", "OverworldDay", "HardmodeNight", "Tunnels", "Desert", "Feralas",
                "GreatUndergroundRivers", "UndergroundDesert", "Sandstorm", "Hallow", "UndergroundHallow",
                "Ocean", "MoltenTemple", "Dungeon", "Eerie", "UndergroundEerie", "Jungle", "UndergroundJungle",
                "Snow", "UndergroundSnow", "CorruptionDay", "CorruptionUndergroundDay", "CorruptionNight",
                "UndergroundCorruptionNight", "Crimson", "MetroidUndergroundDepths", "UnderworldNight",
                "Space", "Mushrooms", "UndergroundMushrooms", "UndergroundHallowOld", "Catacombs", "Rain",
                "JungleRain", "Pillars", "ForgottenCity", "WyvernMageFortress", "JungleVillage", "Caverns",
                "SkyTemple", "WaterTemple", "Tomb", "Ending", "OldOnesTree", "DarkTower", "Witchlands",
                "Eternia", "GoblinInvasion", "Invader", "SlugBattle", "Gwyn", "God-DevouringSerpent",
                "Boss1", "Boss2", "Boss3", "Boss4", "Boss5", "Boss6", "Boss7", "Boss8", "Boss9", "Boss10",
                "Boss11", "Boss12", "Boss13", "Boss14", "Boss15", "Boss16", "Boss17", "Boss18", "Boss19",
                "Boss22", "Boss23", "Boss24", "Cavern"
            };

            foreach (string track in trackNames)
            {
                try
                {
                    int slot = MusicLoader.GetMusicSlot(this, "Sounds/Music/" + track);
                    if (slot >= 0)
                    {
                        RegisteredTracks[slot] = track;
                    }
                }
                catch
                {
                }
            }
        }
    }
    public class tsorcMusicMenu : ModMenu
    {
        private const int AnimationFrameCount = 36;
        private const int AnimationFrameWidth = 960;
        private const int AnimationFrameHeight = 512;
        private const int AnimationAtlasColumns = 4;
        private const int AnimationFramesPerAtlas = 20;
        private const float AnimationSecondsPerFrame = 0.11f;

        private Asset<Texture2D> logo;
        private Asset<Texture2D>[] backgroundAtlases;

        public override int Music => MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Night");
        public override string Name => "The Story of Red Cloud";
        public override Asset<Texture2D> Logo => logo ??= ModContent.Request<Texture2D>("tsorcMusic/MainMenu/tsorc_logo", AssetRequestMode.ImmediateLoad);

        public override void Load()
        {
            if (!Main.dedServ)
            {
                backgroundAtlases = new[]
                {
                    ModContent.Request<Texture2D>("tsorcMusic/MainMenu/praise_the_sun_background_atlas_0", AssetRequestMode.ImmediateLoad),
                    ModContent.Request<Texture2D>("tsorcMusic/MainMenu/praise_the_sun_background_atlas_1", AssetRequestMode.ImmediateLoad)
                };
            }
        }

        public override void Unload()
        {
            logo = null;
            backgroundAtlases = null;
        }

        public override void Update(bool isOnTitleScreen)
        {
            Main.curMusic = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Night");
        }

        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            DrawMenuBackground(spriteBatch);

            Texture2D logoTexture = Logo.Value;
            float maxLogoWidth = Main.screenWidth * 0.58f;
            float maxLogoHeight = Main.screenHeight * 0.42f;
            logoScale = MathHelper.Min(maxLogoWidth / logoTexture.Width, maxLogoHeight / logoTexture.Height) * 0.8f;
            logoRotation = 0f;
            logoDrawCenter = new Vector2(Main.screenWidth * 0.5f, Main.screenHeight * 0.18f);
            drawColor = Color.White;

            return true;
        }

        private void DrawMenuBackground(SpriteBatch spriteBatch)
        {
            if (backgroundAtlases == null)
            {
                return;
            }

            int frame = (int)(Main.GlobalTimeWrappedHourly / AnimationSecondsPerFrame) % AnimationFrameCount;
            int atlasIndex = frame / AnimationFramesPerAtlas;
            int localFrame = frame % AnimationFramesPerAtlas;
            Asset<Texture2D> atlas = backgroundAtlases[atlasIndex];
            if (atlas?.IsLoaded != true)
            {
                return;
            }

            Rectangle source = new Rectangle(
                localFrame % AnimationAtlasColumns * AnimationFrameWidth,
                localFrame / AnimationAtlasColumns * AnimationFrameHeight,
                AnimationFrameWidth,
                AnimationFrameHeight);

            float scale = MathHelper.Max((float)Main.screenWidth / AnimationFrameWidth, (float)Main.screenHeight / AnimationFrameHeight);
            Vector2 size = new Vector2(AnimationFrameWidth, AnimationFrameHeight) * scale;
            Vector2 position = new Vector2((Main.screenWidth - size.X) * 0.5f, (Main.screenHeight - size.Y) * 0.5f);

            spriteBatch.Draw(atlas.Value, position, source, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }

    public class tsorcMusicScene : ModSceneEffect
    {
        public static int DebugLastMusicSlot { get; internal set; } = 0;
        public static SceneEffectPriority DebugLastPriority { get; internal set; } = SceneEffectPriority.None;

        private ulong cachedSelectionTick = ulong.MaxValue;
        private Tuple<int, SceneEffectPriority> cachedSelection = new Tuple<int, SceneEffectPriority>(0, SceneEffectPriority.None);
        private int catacombsDeepMusic = -1;
        private bool catacombsDeepMusicWasPlaying;

        public override int Music => GetSelectedMusic().Item1;
        public override SceneEffectPriority Priority => GetSelectedMusic().Item2;

        private Tuple<int, SceneEffectPriority> GetSelectedMusic()
        {
            ulong currentTick = (ulong)Main.GameUpdateCount;
            if (cachedSelectionTick != currentTick)
            {
                cachedSelection = SelectMusic();
                cachedSelectionTick = currentTick;
            }

            return cachedSelection;
        }

        private static Mod cachedRevampMod;
        private static readonly Dictionary<string, int> cachedNpcTypes = new Dictionary<string, int>(StringComparer.Ordinal);
        private static readonly Dictionary<string, bool> cachedInvaderTypes = new Dictionary<string, bool>(StringComparer.Ordinal);
        private static readonly Dictionary<string, bool> cachedDemonTypes = new Dictionary<string, bool>(StringComparer.Ordinal);
        private static readonly HashSet<string> excludedInvaderPuppetNames = new HashSet<string>(StringComparer.Ordinal)
        {
            "CrystalKnight",
            "DarkrootSentry",
            "GhostOfTheForgottenWarrior",
            "GhostOfTheForgottenKnight",
            "GhostOfTheDarkmoonKnight",
            "ArtoriasPhantom"
        };
        private static readonly string[] DemonFamilyNpcNames =
        {
            "OolacileDemon",
            "DefiledDemon",
            "AncientDemon",
            "AncientOolacileDemon",
            "AncientDemonOfTheAbyss"
        };
        private static readonly string[] GrandOccultistNpcNames =
        {
            "GrandOccultist",
            "AbysmalOolacileSorcerer",
            "AbysmalOolacileSorcererOriginal"
        };
        private static readonly string[] AttraidiesPhase1To3NpcNames =
        {
            "DarkShogunMask",
            "DarkDragonMask",
            "Okiku",
            "BrokenOkiku",
            "OldDarkShogunMask",
            "OldDarkDragonMask",
            "OldOkiku",
            "OldBrokenOkiku"
        };
        private static readonly string[] AttraidiesPhase4NpcNames =
        {
            "AttraidiesMimic",
            "Attraidies",
            "OldAttraidies"
        };

        internal static void ClearCaches()
        {
            cachedRevampMod = null;
            cachedNpcTypes.Clear();
            cachedInvaderTypes.Clear();
            cachedDemonTypes.Clear();
        }

        private static void EnsureNpcCache(Mod tsorcRevamp)
        {
            if (!ReferenceEquals(cachedRevampMod, tsorcRevamp))
            {
                cachedRevampMod = tsorcRevamp;
                cachedNpcTypes.Clear();
                cachedInvaderTypes.Clear();
                cachedDemonTypes.Clear();
            }
        }

        private static bool TryCallBool(Mod mod, string message)
        {
            try
            {
                return mod.Call(message) is bool value && value;
            }
            catch
            {
                return false;
            }
        }

        public override bool IsSceneEffectActive(Player player)
        {
            if (ModLoader.TryGetMod("tsorcRevamp", out Mod revamp))
            {
                bool remixWorld = TryCallBool(revamp, "IsRemixWorld");
                bool revampOverride = TryCallBool(revamp, "HasActiveMusicOverride");

                // The remix pack owns remix worlds when present. Registered revamp encounters
                // are selected by tsorcRevamp so its registry always has precedence.
                if ((remixWorld && ModLoader.HasMod("tsorcXelvaaMusic")) || revampOverride)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TryGetTsorcNpcType(Mod tsorcRevamp, string internalName, out int npcType)
        {
            EnsureNpcCache(tsorcRevamp);

            if (!cachedNpcTypes.TryGetValue(internalName, out npcType))
            {
                npcType = tsorcRevamp.TryFind<ModNPC>(internalName, out ModNPC npc) ? npc.Type : -1;
                cachedNpcTypes[internalName] = npcType;
            }

            return npcType >= 0;
        }

        private static bool IsTsorcNpcActive(Mod tsorcRevamp, string internalName)
        {
            return TryGetTsorcNpcType(tsorcRevamp, internalName, out int npcType) && NPC.AnyNPCs(npcType);
        }

        private static bool IsAnyTsorcNpcActive(Mod tsorcRevamp, string[] internalNames)
        {
            for (int i = 0; i < internalNames.Length; i++)
            {
                if (IsTsorcNpcActive(tsorcRevamp, internalNames[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsTsorcBossNpcActive(Mod tsorcRevamp, string internalName)
        {
            if (!TryGetTsorcNpcType(tsorcRevamp, internalName, out int npcType))
            {
                return false;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (npc.active && npc.type == npcType && npc.boss)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool InheritsFromTypeName(Type type, string baseTypeFullName)
        {
            while (type != null)
            {
                if (type.FullName == baseTypeFullName)
                {
                    return true;
                }

                type = type.BaseType;
            }

            return false;
        }

        private static bool AnyTsorcRevampInvader(Mod tsorcRevamp)
        {
            EnsureNpcCache(tsorcRevamp);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.ModNPC == null || npc.ModNPC.Mod != tsorcRevamp)
                {
                    continue;
                }

                Type npcType = npc.ModNPC.GetType();
                string fullName = npcType.FullName ?? npc.ModNPC.Name;
                if (!cachedInvaderTypes.TryGetValue(fullName, out bool isLegacyInvader))
                {
                    isLegacyInvader = InheritsFromTypeName(npcType, "tsorcRevamp.NPCs.Invaders.InvaderNPC");
                    cachedInvaderTypes[fullName] = isLegacyInvader;
                }

                if (isLegacyInvader)
                {
                    return true;
                }

                if (npc.boss && !excludedInvaderPuppetNames.Contains(npc.ModNPC.Name))
                {
                    string puppetKey = "puppet:" + fullName;
                    if (!cachedInvaderTypes.TryGetValue(puppetKey, out bool isPuppet))
                    {
                        isPuppet = InheritsFromTypeName(npcType, "tsorcRevamp.NPCs.Invaders.PuppetNPC");
                        cachedInvaderTypes[puppetKey] = isPuppet;
                    }

                    if (isPuppet)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool AnyTsorcRevampDemon(Mod tsorcRevamp)
        {
            EnsureNpcCache(tsorcRevamp);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.ModNPC == null || npc.ModNPC.Mod != tsorcRevamp)
                {
                    continue;
                }

                Type npcType = npc.ModNPC.GetType();
                string fullName = npcType.FullName ?? npc.ModNPC.Name;
                if (!cachedDemonTypes.TryGetValue(fullName, out bool isDemon))
                {
                    isDemon = InheritsFromTypeName(npcType, "tsorcRevamp.NPCs.Bosses.Demons.DemonBase");
                    cachedDemonTypes[fullName] = isDemon;
                }

                if (isDemon)
                {
                    return true;
                }
            }

            return false;
        }

        public Tuple<int, SceneEffectPriority> SelectMusic()
        {
            // Music rules are evaluated from top to bottom. Later matching rules intentionally override earlier ones.
            int Music = 0;
            SceneEffectPriority Priority = SceneEffectPriority.None;
            if (Main.gameMenu)
            {
                // Title screen/main menu music.
                Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/VillageDay");
                Priority = SceneEffectPriority.BiomeMedium;
            }
            else // In-game music selection
            {
                if (Main.LocalPlayer.active)
                {
                    // Default overworld day music for non-special surface biomes.
                    if (Main.LocalPlayer.ZoneOverworldHeight && Main.dayTime && !Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneGlowshroom && !Main.LocalPlayer.ZoneSnow)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/OverworldDay");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }

                    // Forest daytime music, including cases where the forest flag is more specific than the height check above.
                    if (Main.LocalPlayer.ZoneForest && Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/OverworldDay");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }

                    // Default PHM overworld night music for non-desert and non-snow surface areas.
                    else if (Main.LocalPlayer.ZoneOverworldHeight && !Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneSnow && !Main.dayTime && !Main.hardMode)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Night");
                        Priority = SceneEffectPriority.BiomeLow;
                    }


// Default hardmode overworld night music for non-desert and non-snow surface areas.
                    else if (Main.LocalPlayer.ZoneOverworldHeight && !Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneSnow && !Main.dayTime && Main.hardMode)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/HardmodeNight");
                        Priority = SceneEffectPriority.BiomeLow;
                    }


                    // marble and granite caves, hives underground and forests underground
                    if (Main.LocalPlayer.ZoneGranite || Main.LocalPlayer.ZoneMarble || (Main.LocalPlayer.ZoneHive && !Main.LocalPlayer.ZoneOverworldHeight) || (Main.LocalPlayer.ZoneForest && Main.LocalPlayer.ZoneRockLayerHeight))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Tunnels");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }

                    // Surface desert daytime, including mixed desert/jungle and desert/underground-desert edge cases.
                    if (Main.LocalPlayer.ZoneOverworldHeight && Main.dayTime && (Main.LocalPlayer.ZoneDesert || Main.LocalPlayer.ZoneUndergroundDesert))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                        Priority = SceneEffectPriority.BossLow;
                    }

                    // Surface desert night uses the Feralas track.
                    else if (Main.LocalPlayer.ZoneOverworldHeight && !Main.dayTime && (Main.LocalPlayer.ZoneDesert || Main.LocalPlayer.ZoneUndergroundDesert))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Feralas");
                        Priority = SceneEffectPriority.BossLow;
                    }

                    // overworld and desert and daytime
                    //if (Main.LocalPlayer.ZoneOverworldHeight && Main.LocalPlayer.ZoneDesert && Main.dayTime)
                    //{
                    //    Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                    //    Priority = SceneEffectPriority.Event;
                    //}

                    // overworld and underground desert and night
                    //if (Main.LocalPlayer.ZoneOverworldHeight && Main.LocalPlayer.ZoneUndergroundDesert && !Main.dayTime)
                    //{
                    //    Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/GreatUndergroundRivers");
                    //    Priority = SceneEffectPriority.BossLow;
                    //}
                    //// overworld and underground desert and day
                    //else if (Main.LocalPlayer.ZoneOverworldHeight && Main.LocalPlayer.ZoneUndergroundDesert && Main.dayTime)
                    //{
                    //      Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                    //      Priority = SceneEffectPriority.BossLow;
                    //}

                    // overworld and desert and not underground desert
                    //else if (Main.LocalPlayer.ZoneOverworldHeight && Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneUndergroundDesert)
                    //{
                    //    Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                    //    Priority = SceneEffectPriority.BiomeHigh;
                    //}

                    // underground desert
                    if (Main.LocalPlayer.ZoneDirtLayerHeight && Main.LocalPlayer.ZoneUndergroundDesert)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                        Priority = SceneEffectPriority.Event;
                    }
                    else if (Main.LocalPlayer.ZoneRockLayerHeight && Main.LocalPlayer.ZoneUndergroundDesert)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundDesert");
                        Priority = SceneEffectPriority.Event;
                    }
                    else if (Main.LocalPlayer.ZoneDesert)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                        Priority = SceneEffectPriority.Environment;
                    }

                    // sandstorm
                    if (Main.LocalPlayer.ZoneSandstorm)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Sandstorm");
                        Priority = SceneEffectPriority.Environment;
                    }

                    // hallow
                    if (Main.LocalPlayer.ZoneOverworldHeight && Main.LocalPlayer.ZoneHallow)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Hallow");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }
                    else if (Main.LocalPlayer.ZoneDirtLayerHeight && Main.LocalPlayer.ZoneHallow)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundHallow");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }
                    else if (Main.LocalPlayer.ZoneRockLayerHeight && Main.LocalPlayer.ZoneHallow)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundHallow");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }

                    // Ocean, including beach/jungle overlap.
                    if (Main.LocalPlayer.ZoneBeach)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Ocean");
                        Priority = SceneEffectPriority.Event;
                    }

                    // molten temple in hell
                    else if (Main.LocalPlayer.ZoneDungeon && Main.LocalPlayer.ZoneUnderworldHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/MoltenTemple");
                        Priority = SceneEffectPriority.BossLow;
                    }

                    // dungeon and corrupt
                    if (Main.LocalPlayer.ZoneDungeon && Main.LocalPlayer.ZoneCorrupt)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Dungeon");
                        Priority = SceneEffectPriority.BiomeHigh;
                    }

                    // meteor day and night
                    if (Main.LocalPlayer.ZoneMeteor && Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Eerie");
                        Priority = SceneEffectPriority.Environment;
                    }
                    else if (Main.LocalPlayer.ZoneMeteor && !Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundEerie");
                        Priority = SceneEffectPriority.Environment;
                    }

                    // Jungle by height, excluding dungeon and meteor overlaps handled elsewhere.
                    if (Main.LocalPlayer.ZoneJungle && !Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneMeteor && Main.LocalPlayer.ZoneOverworldHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Jungle");
                        Priority = SceneEffectPriority.BiomeLow;
                    }
                    else if (Main.LocalPlayer.ZoneJungle && !Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneMeteor && Main.LocalPlayer.ZoneDirtLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Jungle");
                        Priority = SceneEffectPriority.BiomeLow;
                    }
                    else if (Main.LocalPlayer.ZoneJungle && !Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneMeteor && Main.LocalPlayer.ZoneRockLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundJungle");
                        Priority = SceneEffectPriority.BiomeLow;
                    }

                    // Snow above ground.
                    if (Main.LocalPlayer.ZoneSnow && Main.LocalPlayer.ZoneOverworldHeight && Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundHallow");
                        Priority = SceneEffectPriority.Event;
                    }
                    else if (Main.LocalPlayer.ZoneSnow && Main.LocalPlayer.ZoneOverworldHeight && !Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Snow");
                        Priority = SceneEffectPriority.Event;
                    }
                    else if (Main.LocalPlayer.ZoneSnow)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Snow");
                        Priority = SceneEffectPriority.Event;
                    }
                    // Snow below ground.
                    if (Main.LocalPlayer.ZoneSnow && Main.LocalPlayer.ZoneRockLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundSnow");
                        Priority = SceneEffectPriority.BiomeMedium; //was event
                    }
                    else if (Main.LocalPlayer.ZoneSnow && Main.LocalPlayer.ZoneDirtLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Snow");
                        Priority = SceneEffectPriority.Event;
                    }
                    // Corruption and crimson by height, plus infected jungle/desert overlaps.
                    if (Main.LocalPlayer.ZoneCorrupt && Main.LocalPlayer.ZoneOverworldHeight && Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/CorruptionDay");
                        Priority = SceneEffectPriority.Environment;
                    }
                    else if (Main.LocalPlayer.ZoneCorrupt && Main.LocalPlayer.ZoneDirtLayerHeight && Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/CorruptionDay");
                        Priority = SceneEffectPriority.Environment;
                    }
                    else if (Main.LocalPlayer.ZoneCorrupt && Main.LocalPlayer.ZoneRockLayerHeight && Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/CorruptionUndergroundDay");
                        Priority = SceneEffectPriority.Environment;
                    }
		  else if (Main.LocalPlayer.ZoneCorrupt && Main.LocalPlayer.ZoneOverworldHeight && !Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/CorruptionNight");
                        Priority = SceneEffectPriority.Environment;
                    }
                    else if (Main.LocalPlayer.ZoneCorrupt && Main.LocalPlayer.ZoneDirtLayerHeight && !Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/CorruptionNight");
                        Priority = SceneEffectPriority.Environment;
                    }
                    else if (Main.LocalPlayer.ZoneCorrupt && Main.LocalPlayer.ZoneRockLayerHeight && !Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundCorruptionNight");
                        Priority = SceneEffectPriority.Environment;
                    }

                    else if (Main.LocalPlayer.ZoneCorrupt && Main.LocalPlayer.ZoneDesert)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                        Priority = SceneEffectPriority.Environment;
                    }
                    else if (Main.LocalPlayer.ZoneCrimson && Main.LocalPlayer.ZoneOverworldHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Crimson");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }
                    else if (Main.LocalPlayer.ZoneCrimson && Main.LocalPlayer.ZoneDirtLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Crimson");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }
                    else if (Main.LocalPlayer.ZoneCrimson && Main.LocalPlayer.ZoneRockLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Crimson");
                        Priority = SceneEffectPriority.BiomeHigh;
                    }
                    if (Main.LocalPlayer.ZoneCrimson && Main.LocalPlayer.ZoneJungle)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Crimson");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }
                    // Underworld/Hell day and night.
                    else if (Main.LocalPlayer.ZoneUnderworldHeight && Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/MetroidUndergroundDepths");
                        Priority = SceneEffectPriority.Event;
                    }
                    else if (Main.LocalPlayer.ZoneUnderworldHeight && !Main.dayTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UnderworldNight");
                        Priority = SceneEffectPriority.Event;
                    }
                    // Glowing mushroom biome by height; dungeon overlap gets the old underground hallow track.
                    if (Main.LocalPlayer.ZoneGlowshroom && Main.LocalPlayer.ZoneOverworldHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Space");
                        Priority = SceneEffectPriority.BiomeLow;
                    }
                    else if (Main.LocalPlayer.ZoneGlowshroom && Main.LocalPlayer.ZoneDirtLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Mushrooms");
                        Priority = SceneEffectPriority.BiomeLow;
                    }
                    else if (Main.LocalPlayer.ZoneGlowshroom && !Main.LocalPlayer.ZoneDungeon && Main.LocalPlayer.ZoneRockLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundMushrooms");
                        Priority = SceneEffectPriority.BiomeLow;
                    }
                    else if (Main.LocalPlayer.ZoneGlowshroom && Main.LocalPlayer.ZoneDungeon && Main.LocalPlayer.ZoneRockLayerHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundHallowOld");
                        Priority = SceneEffectPriority.BiomeHigh;
                    }
                    // Space/sky height.
                    if (Main.LocalPlayer.ZoneSkyHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Space");
                        Priority = SceneEffectPriority.Environment;
                    }
                    // Graveyard.
                    if (Main.LocalPlayer.ZoneGraveyard)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Catacombs");
                        Priority = SceneEffectPriority.BiomeHigh;
                    }
                    // rain but not crimson or corruption and above ground! (makes no sense to hear it below ground haha ;P)
                    if (Main.LocalPlayer.ZoneRain && Main.LocalPlayer.ZoneOverworldHeight && !Main.LocalPlayer.ZoneCrimson && !Main.LocalPlayer.ZoneCorrupt)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Rain");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }
                    // Surface jungle rain overrides the generic rain track.
                    if (Main.LocalPlayer.ZoneJungle && Main.LocalPlayer.ZoneRain && Main.LocalPlayer.ZoneOverworldHeight && !Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneMeteor)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/JungleRain");
                        Priority = SceneEffectPriority.BiomeMedium;
                    }
                    // Plain underground/cavern fallback when no special biome/event flags are present.
                    if (Main.LocalPlayer.ZoneDirtLayerHeight && !Main.LocalPlayer.ZoneBeach && !Main.LocalPlayer.ZoneSnow && !Main.LocalPlayer.ZoneCorrupt && !Main.LocalPlayer.ZoneCrimson && !Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneGlowshroom && !Main.LocalPlayer.ZoneHallow && !Main.LocalPlayer.ZoneJungle && !Main.LocalPlayer.ZoneMeteor && !Main.LocalPlayer.ZoneOldOneArmy && !Main.LocalPlayer.ZoneTowerNebula && !Main.LocalPlayer.ZoneTowerSolar && !Main.LocalPlayer.ZoneTowerVortex && !Main.LocalPlayer.ZoneTowerStardust && !Main.LocalPlayer.ZoneUnderworldHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Tunnels");
                        Priority = SceneEffectPriority.Event;
                    }
                    else if (Main.LocalPlayer.ZoneRockLayerHeight && !Main.LocalPlayer.ZoneBeach && !Main.LocalPlayer.ZoneSnow && !Main.LocalPlayer.ZoneCorrupt && !Main.LocalPlayer.ZoneCrimson && !Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneGlowshroom && !Main.LocalPlayer.ZoneHallow && !Main.LocalPlayer.ZoneJungle && !Main.LocalPlayer.ZoneMeteor && !Main.LocalPlayer.ZoneOldOneArmy && !Main.LocalPlayer.ZoneTowerNebula && !Main.LocalPlayer.ZoneTowerSolar && !Main.LocalPlayer.ZoneTowerVortex && !Main.LocalPlayer.ZoneTowerStardust && !Main.LocalPlayer.ZoneUnderworldHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Underground");
                        Priority = SceneEffectPriority.Event;
                    }
                  
                    // Celestial pillars.
                    if (Main.LocalPlayer.ZoneTowerNebula || Main.LocalPlayer.ZoneTowerSolar || Main.LocalPlayer.ZoneTowerStardust || Main.LocalPlayer.ZoneTowerVortex)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Pillars");
                        Priority = SceneEffectPriority.BossHigh;
                    }

                    // Coordinate-based Red Cloud world areas.
                    int playerX = (int)(Main.LocalPlayer.Center.X / 16f);
                    int playerY = (int)(Main.LocalPlayer.Center.Y / 16f);
                    bool playerTileInWorld = playerX >= 0 && playerX < Main.tile.Width && playerY >= 0 && playerY < Main.tile.Height;

                    // Oasis in the desert (this just prevents the music cutting to jungle for 5 sec)
                    if (playerX > 1737 && playerX < 1909 && playerY > 715 && playerY < 857)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Desert");
                        Priority = SceneEffectPriority.BiomeHigh; //Set priority
                    }

                    // Western Ocean (Nora Sea) from Overworld edge up to the edge of space, from volcano mouth to the far left
                    if (playerX > 1 && playerX < 946 && playerY > 90 && playerY < 874)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Ocean");
                        Priority = SceneEffectPriority.BiomeHigh; //Set priority
                    }

                    // village, plus "towns" with 3 or more npcs anywhere
                    if ((playerX > 3999 && playerX < 4393 && playerY > 600 && playerY < 742) || Main.LocalPlayer.townNPCs > 2 || (playerX > 4053 && playerX < 4255 && playerY > 600 && playerY < 765)) //X - left then right coordinate, higher in the sky then lower in ground number
                    {
                        if (Main.dayTime && !Main.hardMode)
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/VillageDay"); //Set town day music
                            Priority = SceneEffectPriority.BiomeMedium; //Set priority
                        }
                        if (Main.dayTime && Main.hardMode)
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/RoundtableHold"); //Set town day music after Red fucks up
                            Priority = SceneEffectPriority.BiomeMedium; //Set priority
                        }
                        if (!Main.dayTime && Main.hardMode)
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/VillageNight"); //Set town night music for hardmode
                            Priority = SceneEffectPriority.BiomeMedium; //Set priority
                        }
                        if (!Main.dayTime && !Main.hardMode)
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/FirelinkShrine"); //Set town night music for pre-HM
                            Priority = SceneEffectPriority.BiomeMedium; //Set priority
                        }
                    }

                    // forgotten city pre-HM
                    if (!Main.LocalPlayer.ZoneOverworldHeight && !Main.LocalPlayer.ZoneUnderworldHeight && Main.dayTime && !Main.hardMode && !Main.LocalPlayer.ZoneSnow && Main.LocalPlayer.ZoneDungeon && Main.LocalPlayer.ZoneJungle)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/ForgottenCity");
                        Priority = SceneEffectPriority.Event;
                    }
                    if (!Main.LocalPlayer.ZoneOverworldHeight && !Main.LocalPlayer.ZoneUnderworldHeight && !Main.dayTime && !Main.hardMode && !Main.LocalPlayer.ZoneSnow && Main.LocalPlayer.ZoneDungeon && Main.LocalPlayer.ZoneJungle)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/GreatUndergroundRivers");
                        Priority = SceneEffectPriority.Event;
                    }

                    // Pre-HM dungeon catch-all; dungeon/jungle overlap is handled by Forgotten City above.
                    if (!Main.hardMode && Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneJungle)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/ForgottenCity");
                        Priority = SceneEffectPriority.Event;
                    }

                    // Forgotten City hardmode experiment, currently disabled.
                    //if (Main.hardMode && (Main.LocalPlayer.ZoneDungeon && !Main.LocalPlayer.ZoneSnow || (Main.LocalPlayer.ZoneDungeon && Main.LocalPlayer.ZoneJungle)))
                    //{
                    //    Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss10");
                    //    Priority = SceneEffectPriority.Event;
                    //}

                    // Wyvern Mage Fortress coordinate rectangle.
                    if (playerX > 6336 && playerX < 7385 && playerY > 90 && playerY < 608)
                    {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/WyvernMageFortress"); 
                            Priority = SceneEffectPriority.BiomeHigh; //Set priority
                    }

                    // Jungle Village coordinate rectangle.
                    if (playerX > 5805 && playerX < 5980 && playerY > 740 && playerY < 900)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/JungleVillage");
                        Priority = SceneEffectPriority.BiomeHigh; //Set priority
                    }

                    // ashen caves
                    //if (playerX > 2439 && playerX < 3100 && playerY > 1733 && playerY < 1920)
                    //{
                    //    Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Caverns");
                    //    Priority = SceneEffectPriority.BiomeHigh; //Set priority
                    //}


                    // Sky Temple islands: Empress arena, Attraidies area, Vortex island, Wise Man island, and far-left island.
                    if ((playerX > 1421 && playerX < 4973 && playerY < 470) || (playerX > 1200 && playerX < 2491 && playerY < 430) || (playerX > 44 && playerX < 1015 && playerY < 580))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/SkyTemple");
                        Priority = SceneEffectPriority.BiomeMedium; //Set priority
                    }

                    // Molten Sky Temple: hardmode, deep-map sky temple walls.
                    if (Main.hardMode && playerTileInWorld)
                    {
                        if (playerY > 1685 && Main.tile[playerX, playerY] != null && (Main.tile[playerX, playerY].WallType == WallID.PinkDungeonSlabUnsafe || Main.tile[playerX, playerY].WallType == WallID.StarlitHeavenWallpaper))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/SkyTemple");
                            Priority = SceneEffectPriority.BiomeHigh; //Set priority
                        }
                    }

                    // Water temple: hardmode green dungeon walls and ice walls.
                    if (Main.hardMode && playerTileInWorld)
                    {
                        if (Main.tile[playerX, playerY] != null && (Main.tile[playerX, playerY].WallType == WallID.GreenDungeonTileUnsafe || Main.tile[playerX, playerY].WallType == WallID.GreenDungeonSlabUnsafe || Main.tile[playerX, playerY].WallType == WallID.IceUnsafe))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/WaterTemple");
                            Priority = SceneEffectPriority.BossLow;
                        }
                    }

                    // Shadow Temple: hardmode pink dungeon or crystal walls.
                    if (Main.hardMode && playerTileInWorld)
                    {
                        if (Main.tile[playerX, playerY] != null && (Main.tile[playerX, playerY].WallType == WallID.PinkDungeonUnsafe || Main.tile[playerX, playerY].WallType == WallID.Crystal))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Dungeon");
                            Priority = SceneEffectPriority.BossLow;
                        }
                    }

                    // Catacombs of the Deep: pink dungeon tile walls.
                    if (playerTileInWorld)
                    {
                        if (Main.tile[playerX, playerY] != null && (Main.tile[playerX, playerY].WallType == WallID.PinkDungeonTileUnsafe))
                        {
                            int catacombsSlot = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Catacombs");
                            int tombSlot = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Tomb");

                            var audioTracks = ((LegacyAudioSystem)Main.audioSystem).AudioTracks;
                            bool selectedTrackIsPlaying = catacombsDeepMusic >= 0 && catacombsDeepMusic < audioTracks.Length && audioTracks[catacombsDeepMusic] != null && audioTracks[catacombsDeepMusic].IsPlaying;

                            // Roll only when entering this area, or after the selected track has played and then stops.
                            if ((catacombsDeepMusic != catacombsSlot && catacombsDeepMusic != tombSlot) || (catacombsDeepMusicWasPlaying && !selectedTrackIsPlaying))
                            {
                                catacombsDeepMusic = Main.rand.Next(3) == 0 ? tombSlot : catacombsSlot;
                                catacombsDeepMusicWasPlaying = false;
                            }
                            else if (selectedTrackIsPlaying)
                            {
                                catacombsDeepMusicWasPlaying = true;
                            }

                            Music = catacombsDeepMusic;
                            Priority = SceneEffectPriority.BossLow;
                        }
                        else
                        {
                            catacombsDeepMusic = -1;
                            catacombsDeepMusicWasPlaying = false;
                        }
                    }

                    // Pyramid coordinate rectangles.
                    if ((playerX > 5665 && playerX < 6025 && playerY > 1600 && playerY < 1805) || (playerX > 6000 && playerX < 6123 && playerY > 1671 && playerY < 1800))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Ending");
                        Priority = SceneEffectPriority.BossLow; //Set priority
                    }

                    // Old One's Tree coordinate rectangle.
                    if (playerX > 2535 && playerX < 2850 && playerY > 1055 && playerY < 1550)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/OldOnesTree");
                        Priority = SceneEffectPriority.BossLow; //Set priority
                    }

                    // Dark Tower coordinate rectangle.
                    if (playerX > 1310 && playerX < 1460 && playerY > 354 && playerY < 1076)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/DarkTower");
                        Priority = SceneEffectPriority.BossLow; //Set priority
                    }

                    // Lihzahrd Temple walls, unless Golem is active.
                    if (playerTileInWorld)
                    {
                        if (Main.tile[playerX, playerY] != null && (Main.tile[playerX, playerY].WallType == WallID.LihzahrdBrickUnsafe || Main.tile[playerX, playerY].WallType == WallID.DiscWall) && !NPC.AnyNPCs(245))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundDesert");
                            Priority = SceneEffectPriority.BossLow;
                        }
                    }

                    // Tomb of Gwyn: underground obsidian/titanstone walls above the underworld.
                    if (!Main.LocalPlayer.ZoneUnderworldHeight && playerY < 1700 && !Main.LocalPlayer.ZoneOverworldHeight && playerTileInWorld)
                    {
                        if (Main.tile[playerX, playerY] != null && (Main.tile[playerX, playerY].WallType == WallID.ObsidianBrickUnsafe || Main.tile[playerX, playerY].WallType == WallID.TitanstoneBlock))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Ending");
                            Priority = SceneEffectPriority.BossLow;
                        }
                    }
                  

                    // Witchlands: deep Titanstone Block Wall, or the underworld X range from 2629 to 3354.
                    if (playerTileInWorld)
                    {
                        bool deepTitanstoneWall = playerY >= 1700 && Main.tile[playerX, playerY] != null && Main.tile[playerX, playerY].WallType == WallID.TitanstoneBlock;
                        bool witchlandsUnderworldRange = Main.LocalPlayer.ZoneUnderworldHeight && playerX >= 2629 && playerX <= 3354;
                        if (deepTitanstoneWall || witchlandsUnderworldRange)
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Witchlands");
                            Priority = SceneEffectPriority.BossLow;
                        }
                    }
                    // Frozen Ocean coordinate rectangle, with day and night variants.
                    if (playerTileInWorld)
                    {
                        if (playerX > 7600 && playerX < 8370 && playerY > 567 && playerY < 1170 && !Main.dayTime)
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundHallow");
                            Priority = SceneEffectPriority.BossLow;
                        }
                        if (playerX > 7600 && playerX < 8370 && playerY > 567 && playerY < 1170 && Main.dayTime)
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Snow");
                            Priority = SceneEffectPriority.BossLow;
                        }
                    }

                    // Burnt Village before Eye of Cthulhu, Eater of Worlds/Brain, and Skeletron are all defeated.
                    if (playerX > 4773 && playerX < 4955 && playerY > 823 && playerY < 883 && (!NPC.downedBoss1 || !NPC.downedBoss2 || !NPC.downedBoss3)) 
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Night");
                        Priority = SceneEffectPriority.BossLow;
                    }

                    // Randomize song for a single biome code, untested
                    //	if (music != MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Jungle") && MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Jungle2");)
                    //	{
                    //		int songType = Main.rand.Next(2);
                    //		if (songType == 0) Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Jungle");
                    //		if (songType == 1) Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Jungle2");
                    //	}


                    // Vanilla Enemies
                    if (NPC.AnyNPCs(343)) // Yeti
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Cavern");
                        Priority = SceneEffectPriority.Event;
                    }

                    if (NPC.AnyNPCs(243)) // Ice Golem
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Cavern");
                        Priority = SceneEffectPriority.BossLow;
                    }

                    if (NPC.AnyNPCs(578) && !(NPC.AnyNPCs(548) || NPC.AnyNPCs(549) || NPC.AnyNPCs(554) || NPC.AnyNPCs(563))) // DD2LightningBugT3
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/UndergroundMushrooms");
                        Priority = SceneEffectPriority.BossLow;
                    }

                    if (NPC.AnyNPCs(548) || NPC.AnyNPCs(549)) // ETERNIA EVENT
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Eternia");
                        Priority = SceneEffectPriority.BossLow;
                    }

                    // Vanilla Bosses
                    if (NPC.AnyNPCs(4)) // Eye of Cthulhu 
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss1");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(668)) // Deerclops
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss12");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(50)) // King Slime
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss10");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(13)) // Eater of Worlds
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss3");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(636)) // Empress of Light
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss23");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(266)) // Brain of Cthulhu
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss3");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(222)) // Queen Bee
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss1");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(35)) // Skeletron
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Sandstorm");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    else if (NPC.AnyNPCs(113)) // Wall of Flesh
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss17");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    else if (NPC.AnyNPCs(245)) // Golem
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss7");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    else if (NPC.AnyNPCs(246)) // Golem Head
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss7");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    else if (NPC.AnyNPCs(262)) // Plantera
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss14");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    else if (NPC.AnyNPCs(370)) // Duke Fishron
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss3");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(439)) // Lunatic Cultist
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss2");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    if (NPC.AnyNPCs(657)) // Queen Slime
                    {
                    	Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss2");
                    	Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(134)) // The Destroyer
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss7");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(125) || NPC.AnyNPCs(126)) // The Twins
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss11");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    else if (NPC.AnyNPCs(127)) // Skeletron Prime
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss6");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    if (NPC.AnyNPCs(398) || NPC.AnyNPCs(397) || NPC.AnyNPCs(396)) // Moon Lord
                    {
                        //Main.NewText("the thing is playing yes");
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss5");
                        Priority = SceneEffectPriority.BossHigh;
                    }

                    // Events
                    

                    // Old One Army.
                    if (Main.LocalPlayer.ZoneOldOneArmy)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss19");
                        Priority = SceneEffectPriority.Event;
                    }
                    // Blood Moon.
                    else if (Main.bloodMoon && Main.LocalPlayer.ZoneOverworldHeight)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Pillars");
                        Priority = SceneEffectPriority.Event;
                    }
                    // Solar Eclipse.
                    if (Main.eclipse && Main.dayTime && Main.LocalPlayer.ZoneOverworldHeight) 
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Space");
                        Priority = SceneEffectPriority.Event;
                    }
                    // Goblin Invasion
                    if (NPC.AnyNPCs(26) || NPC.AnyNPCs(27) || NPC.AnyNPCs(28) || NPC.AnyNPCs(29) || NPC.AnyNPCs(111) || NPC.AnyNPCs(471))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/GoblinInvasion");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    // Pirate Invasion (213 Pirate Deckhand, 216 Pirate Captain, 491 Flying Dutchman)
                    if (NPC.AnyNPCs(213) || NPC.AnyNPCs(216) || NPC.AnyNPCs(491))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss4");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    // Pumpkin Moon (551 Mourning Wood, 552 Pumpking)
                    if (NPC.AnyNPCs(551) || NPC.AnyNPCs(552))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss10");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    // Frost Moon (344 Everscream, 345 Santa-NK1, 346 Ice Queen)
                    if (NPC.AnyNPCs(344) || NPC.AnyNPCs(345) || NPC.AnyNPCs(346))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss4");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    // Martian Madness (381 Martian Walker, 390 Martian Saucer)
                    if (NPC.AnyNPCs(381) || NPC.AnyNPCs(390))
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss11");
                        Priority = SceneEffectPriority.BossMedium;
                    }
                    // Slime Rain.
                    if (Main.slimeRain)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Rain");
                        Priority = SceneEffectPriority.BossLow;
                    }
                    // Torch God.
                    if (Main.LocalPlayer.happyFunTorchTime)
                    {
                        Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Invader");
                        Priority = SceneEffectPriority.BossHigh;
                    }

                    // Red Cloud Music

                    Mod tsorcRevamp;
                    ModLoader.TryGetMod("tsorcRevamp", out tsorcRevamp);
                    if (tsorcRevamp != null)
                    {
                        // Red Cloud Invaders: default track for any active invader/boss-puppet subclass, with specific invaders overriding below.
                        if (AnyTsorcRevampInvader(tsorcRevamp))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/SlugBattle");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Abyssal Ninja (also checks legacy internal name)
                        if (IsTsorcNpcActive(tsorcRevamp, "AbyssalNinja") || IsTsorcNpcActive(tsorcRevamp, "AbyssalNinjaInvader"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss24");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Studded Leather Warrior
                        if (IsTsorcNpcActive(tsorcRevamp, "StuddedLeatherWarrior"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss22");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Red Cloud Boss Music
                        // Pinwheel
                        if (IsTsorcNpcActive(tsorcRevamp, "Pinwheel"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss18");
                            Priority = SceneEffectPriority.BossMedium;
                        }                      

                        // The Machine
                        if (IsTsorcNpcActive(tsorcRevamp, "TheMachine"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss11");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Gravelord Nito
                        if (IsTsorcNpcActive(tsorcRevamp, "GravelordNito"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Sandstorm");
                            Priority = SceneEffectPriority.BossHigh;
                        }

                        // Vessel of Souls
                        if (IsTsorcNpcActive(tsorcRevamp, "VesselOfSouls"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss15");
                            Priority = SceneEffectPriority.BossMedium;
                        }
                        
                        // Red Knight 
                        if (IsTsorcNpcActive(tsorcRevamp, "RedKnight"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Sandstorm");
                            Priority = SceneEffectPriority.BossLow;
                        }

                        // Great Red Knight 
                        if (IsTsorcNpcActive(tsorcRevamp, "GreatRedKnight"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss13");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Black Knight
                        if (IsTsorcNpcActive(tsorcRevamp, "BlackKnight"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss15");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Leonhard Phase 1
                        if (IsTsorcNpcActive(tsorcRevamp, "LeonhardPhase1"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Invader");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Mirror Invader
                        if (IsTsorcNpcActive(tsorcRevamp, "MirrorInvader"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss19");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Blaidd
                        if (IsTsorcNpcActive(tsorcRevamp, "Blaidd"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss4");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Gigas
                        if (IsTsorcNpcActive(tsorcRevamp, "Gigas"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/GoblinInvasion");
                            Priority = SceneEffectPriority.BossLow;
                        }

                        // Ice Gigas
                        if (IsTsorcNpcActive(tsorcRevamp, "IceGigas"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss12");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Lothric Black Knight
                        if (IsTsorcNpcActive(tsorcRevamp, "LothricBlackKnight"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Invader");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Demon Family (matches DemonBase subclasses plus current and legacy names)
                        if (AnyTsorcRevampDemon(tsorcRevamp) || IsAnyTsorcNpcActive(tsorcRevamp, DemonFamilyNpcNames))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss15");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Hero of Lumelia
                        if (IsTsorcNpcActive(tsorcRevamp, "HeroofLumelia"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss2");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Owl Father
                        if (IsTsorcNpcActive(tsorcRevamp, "OwlFather"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss19");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Dread Wraith
                        if (IsTsorcNpcActive(tsorcRevamp, "DreadWraith"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss17");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Jungle Wyvern
                        if (IsTsorcNpcActive(tsorcRevamp, "JungleWyvernHead"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss10");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // The Rage
                        if (IsTsorcNpcActive(tsorcRevamp, "TheRage"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss7");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // The Sorrow
                        if (IsTsorcNpcActive(tsorcRevamp, "TheSorrow"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss12");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // The Hunter
                        if (IsTsorcNpcActive(tsorcRevamp, "TheHunter"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss10");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // The Triad
                        if (IsTsorcNpcActive(tsorcRevamp, "Cataluminance") || IsTsorcNpcActive(tsorcRevamp, "RetinazerV2") || IsTsorcNpcActive(tsorcRevamp, "SpazmatismV2"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss8"); // trying boss 8 instead of 9 since 8 is only used 1 other time and it's too good to only hear once
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Artorias
                        if (IsTsorcNpcActive(tsorcRevamp, "Artorias"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss6");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Witchking
                        if (IsTsorcNpcActive(tsorcRevamp, "Witchking"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss14");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Blight
                        if (IsTsorcNpcActive(tsorcRevamp, "Blight"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Pillars");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Wyvern Mage and Mecha Dragon
                        if (IsTsorcNpcActive(tsorcRevamp, "WyvernMage") || IsTsorcNpcActive(tsorcRevamp, "MechaDragonHead"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss12");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Gaibon and Slogra
                        if (IsTsorcNpcActive(tsorcRevamp, "Gaibon") || IsTsorcNpcActive(tsorcRevamp, "Slogra"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss7");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Serris and Serris X
                        if (IsTsorcNpcActive(tsorcRevamp, "SerrisHead") || IsTsorcNpcActive(tsorcRevamp, "SerrisX"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss19");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Fiends

                        // Earth Fiend Lich and Lich King serpent.
                        if (IsTsorcNpcActive(tsorcRevamp, "EarthFiendLich") || IsTsorcNpcActive(tsorcRevamp, "LichKingSerpentHead"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss16");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Fire Fiend Marilith
                        if (IsTsorcNpcActive(tsorcRevamp, "FireFiendMarilith"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss16");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Water Fiend Kraken
                        if (IsTsorcNpcActive(tsorcRevamp, "WaterFiendKraken"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss12");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Chaos
                        if (IsTsorcNpcActive(tsorcRevamp, "Chaos"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss14");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Dark Cloud
                        if (IsTsorcNpcActive(tsorcRevamp, "DarkCloud"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss11");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Death and True Death
                        if (IsTsorcNpcActive(tsorcRevamp, "Death") || IsTsorcNpcActive(tsorcRevamp, "TrueDeath"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss13");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Wyvern Mage Shadow and Ghost Dragon
                        if (IsTsorcNpcActive(tsorcRevamp, "WyvernMageShadow") || IsTsorcNpcActive(tsorcRevamp, "GhostDragonHead"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/God-DevouringSerpent");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Hellkite Dragon and boss Hellkite Drake (skip wild Primordial drakes whose boss flag is false)
                        if (IsTsorcNpcActive(tsorcRevamp, "HellkiteDragonHead") || IsTsorcBossNpcActive(tsorcRevamp, "HellkiteDrake"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/God-DevouringSerpent");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Seath the Scaleless and Primordial Crystal
                        if (IsTsorcNpcActive(tsorcRevamp, "SeathTheScalelessHead") || IsTsorcNpcActive(tsorcRevamp, "PrimordialCrystal"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss9");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Grand Occultist (formerly Abysmal Oolacile Sorcerer)
                        if (IsAnyTsorcNpcActive(tsorcRevamp, GrandOccultistNpcNames))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss14");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Gwyn
                        if (IsTsorcNpcActive(tsorcRevamp, "Gwyn"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Gwyn");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Prime Gwyn
                        if (IsTsorcNpcActive(tsorcRevamp, "PrimeGwyn"))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss8");
                            Priority = SceneEffectPriority.BossMedium;
                        }

                        // Attraidies phases (current and legacy Old* variants)
                        if (IsAnyTsorcNpcActive(tsorcRevamp, AttraidiesPhase1To3NpcNames))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss5");
                            Priority = SceneEffectPriority.BossHigh;
                        }
                        if (IsAnyTsorcNpcActive(tsorcRevamp, AttraidiesPhase4NpcNames))
                        {
                            Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, "Sounds/Music/Boss8");
                            Priority = SceneEffectPriority.BossMedium;
                        }
                        
                    }
                }
            }

            // If no rule matched, still return a custom track so vanilla music has no empty slot to reclaim.
            if (Music == 0)
            {
                Music = MusicLoader.GetMusicSlot(tsorcMusic.instance, Main.dayTime ? "Sounds/Music/OverworldDay" : "Sounds/Music/Night");
                Priority = SceneEffectPriority.BiomeMedium;
            }

            DebugLastMusicSlot = Music;
            DebugLastPriority = Priority;

            // Priority only decides competition with other scene effects; rule order above decides which tsorcMusic track wins.
            // Use the maximum priority so vanilla scene effects do not seep through this always-active replacement scene.
            Priority = SceneEffectPriority.BossHigh;
            return new Tuple<int, SceneEffectPriority>(Music, Priority);
        }        
    }

    public class tsorcMusicDebugSystem : ModSystem
    {
        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            if (Main.gameMenu || !ModContent.GetInstance<tsorcMusicConfig>().Debug)
                return;

            Player player = Main.LocalPlayer;
            if (player == null || !player.active)
                return;

            int playerX = (int)(player.Center.X / 16f);
            int playerY = (int)(player.Center.Y / 16f);

            int playingSlot = Main.curMusic;
            string playingTrackName = tsorcMusic.GetTrackName(playingSlot);

            int targetSlot = tsorcMusicScene.DebugLastMusicSlot;
            string targetTrackName = tsorcMusic.GetTrackName(targetSlot);

            List<string> activeZones = new List<string>();
            if (player.ZoneOverworldHeight) activeZones.Add("Overworld");
            if (player.ZoneDirtLayerHeight) activeZones.Add("DirtLayer");
            if (player.ZoneRockLayerHeight) activeZones.Add("RockLayer");
            if (player.ZoneUnderworldHeight) activeZones.Add("Underworld");
            if (player.ZoneSkyHeight) activeZones.Add("Space");
            if (player.ZoneForest) activeZones.Add("Forest");
            if (player.ZoneDesert) activeZones.Add("Desert");
            if (player.ZoneUndergroundDesert) activeZones.Add("UndergroundDesert");
            if (player.ZoneSnow) activeZones.Add("Snow");
            if (player.ZoneJungle) activeZones.Add("Jungle");
            if (player.ZoneBeach) activeZones.Add("Beach");
            if (player.ZoneDungeon) activeZones.Add("Dungeon");
            if (player.ZoneHallow) activeZones.Add("Hallow");
            if (player.ZoneCorrupt) activeZones.Add("Corruption");
            if (player.ZoneCrimson) activeZones.Add("Crimson");
            if (player.ZoneGlowshroom) activeZones.Add("Mushroom");
            if (player.ZoneMeteor) activeZones.Add("Meteor");
            if (player.ZoneGraveyard) activeZones.Add("Graveyard");
            if (player.ZoneRain) activeZones.Add("Rain");
            if (player.ZoneSandstorm) activeZones.Add("Sandstorm");
            if (player.ZoneOldOneArmy) activeZones.Add("OldOneArmy");

            string zoneString = activeZones.Count > 0 ? string.Join(", ", activeZones) : "None";

            string debugText = $"[TSORC Music Debug]\n" +
                               $"Playing Track: {playingTrackName} (Slot {playingSlot})\n" +
                               $"Target Track: {targetTrackName} (Slot {targetSlot})\n" +
                               $"Selected Priority: {tsorcMusicScene.DebugLastPriority}\n" +
                               $"Tile Coords: ({playerX}, {playerY})\n" +
                               $"Active Biomes: {zoneString}";

            Vector2 position = new Vector2(20, Main.screenHeight - 165);
            Vector2 textSize = FontAssets.MouseText.Value.MeasureString(debugText);

            spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)position.X - 8, (int)position.Y - 8, (int)textSize.X + 16, (int)textSize.Y + 16), Color.Black * 0.75f);
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, debugText, position, Color.Cyan, 0f, Vector2.Zero, Vector2.One);
        }
    }
}
