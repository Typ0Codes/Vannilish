using System.Drawing;
using BepInEx;
using UnboundLib;
using UnboundLib.Cards;
using HarmonyLib;
using CardChoiceSpawnUniqueCardPatch.CustomCategories;
using ModsPlus;
using Vannilish.Cards;
using CardThemeLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using UnityEngine;


namespace Vannilish
{
    // These are the mods required for our mod to work
    [BepInDependency("com.willis.rounds.unbound", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.moddingutils", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pykess.rounds.plugins.cardchoicespawnuniquecardpatch", BepInDependency.DependencyFlags.HardDependency)]
    // Declares our mod to Bepin
    [BepInPlugin("com.SLDTyp0.rounds.Vannilish", "Vannilish", "0.0.6")]
    // The game our mod is associated with
    [BepInProcess("Rounds.exe")]
    public class Vannilish : BaseUnityPlugin
    {
        private const string ModId = "com.SLDTyp0.rounds.Vannilish";
        private const string ModName = "Vannilish";
        public const string Version = "0.0.6"; // What version are we on (major.minor.patch)?
        public const string ModInitials = "VAI";
        private const string CompatabilityModName = "Vannilish";
        public static Vannilish instance{get; private set;}
        
        



        void Awake()
        {
            // Use this to call any harmony patch files your mod may have
            var harmony = new Harmony(ModId);
            harmony.PatchAll();
        }
        void Start()
        {
            
            CardThemeLib.CardThemeLib.instance.CreateOrGetType("Movement", new CardThemeColor() { bgColor = new UnityEngine.Color(0.19f, 0.18f, 0.0f), targetColor = new UnityEngine.Color(1.0f, 0.45f, 0.0f) });
            CardThemeLib.CardThemeLib.instance.CreateOrGetType("Size", new CardThemeColor() { bgColor = new UnityEngine.Color(0.19f, 0.18f, 0.0f), targetColor = new UnityEngine.Color(0.1f, 0.5f, 0.0f) });
            
            instance = this;
            CustomCard.BuildCard<MachineGun>();
            CustomCard.BuildCard<Mouse>();
            CustomCard.BuildCard<BulletTime>();
            CustomCard.BuildCard<Elephant>();
            CustomCard.BuildCard<DeadEye>();
            CustomCard.BuildCard<Astronaut>();
            CustomCard.BuildCard<Flash>();
            CustomCard.BuildCard<AbyssalBlock>();
            CustomCard.BuildCard<DoubleJump>();
            CustomCard.BuildCard<QuickDraw>();
            CustomCard.BuildCard<Speedster>();
            CustomCard.BuildCard<Unblockable>();
            //CustomCard.BuildCard<FrozenBullets>();
        }
    }
}