using FrooxEngine;
using HarmonyLib;
using ResoniteModLoader;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;



namespace ResoniteStopSRanipal
{
    public class ResoniteStopSRanipal : ResoniteMod
    {
        public override string Name => "Resonite Stop SRanipal";
        public override string Author => "989onan";
        public override string Version => "0.0.0";

        
        public override void OnEngineInit()
        {
            Harmony harmony = new Harmony($"{Author}.{Name}");
            Msg("Starting the Stop SRanipal Mod!");
            harmony.PatchAll();
        }


        [HarmonyPatch]
        public class StopSRanipal
        {
            [HarmonyPatch(typeof(ViveProEyeTrackingDriver), "ShouldRegister")]
            [HarmonyTranspiler]
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {

                List<CodeInstruction> codeInstructions = new List<CodeInstruction>(instructions);

                codeInstructions.InsertRange(0, [
                    new CodeInstruction(OpCodes.Ldc_I4_0), // Load false onto the stack
                    new CodeInstruction(OpCodes.Ret), // Stop loading this shit.
                    ]);
                Msg("Stop SRanipal is loaded. It will prevent the ViveProEyeTrackingDriver from registering now!");
                return codeInstructions;
            }
        }


    }
}
