// 

using System;
using System.ComponentModel;
using SilkySouls2.Interfaces;
using SilkySouls2.Utilities;

namespace SilkySouls2.Memory
{
    public enum GameEdition
    {
        Vanilla,
        Scholar
    }

    public enum Patch
    {
        Vanilla1_0_11,
        Vanilla1_0_12,
        Scholar1_0_2,
        Scholar1_0_3
    }

    public class GameVersionInfo
    {
        public GameEdition Edition { get; set; }
        public Patch PatchVersion { get; set; }
    }

    public static class PatchManager
    {
        public static GameVersionInfo Current { get; private set; }

        public static bool IsScholar() => Current?.Edition == GameEdition.Scholar;

        public static bool IsInitialized { get; set; }

        public static bool TryDetectVersion(IMemoryService memoryService)
        {
            var isScholar = !memoryService.IsWow64;
            Current = CreateVersionInfo(isScholar, isScholar ? Patch.Scholar1_0_3 : Patch.Vanilla1_0_12);

            try
            {
                var module = memoryService.TargetProcess?.MainModule;
                if (module == null) return false;

                var fileVersion = module.FileVersionInfo.FileVersion;
                Patch? patch = (isScholar, fileVersion) switch
                {
                    (false, "1,0,11,0") => Patch.Vanilla1_0_11,
                    (false, "1,0,12,0") => Patch.Vanilla1_0_12,
                    (true, "1,0,2,0") => Patch.Scholar1_0_2,
                    (true, "1,0,3,0") => Patch.Scholar1_0_3,
                    _ => null
                };

                DebugLog.Log($"Edition: {Current.Edition}, FileVersion: {fileVersion}, " +
                             $"Patch: {patch?.ToString() ?? "Unknown (using AOB fallback)"}");

                if (patch == null)
                {
                    IsInitialized = true;
                    return false;
                }

                Current = CreateVersionInfo(isScholar, patch.Value);
                IsInitialized = Offsets.InitializeStatics(memoryService.BaseAddress);
                return IsInitialized;
            }
            catch (Win32Exception)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                // Process has exited
                return false;
            }
        }

        private static GameVersionInfo CreateVersionInfo(bool isScholar, Patch patch) => new()
        {
            Edition = isScholar ? GameEdition.Scholar : GameEdition.Vanilla,
            PatchVersion = patch
        };
    }
}
