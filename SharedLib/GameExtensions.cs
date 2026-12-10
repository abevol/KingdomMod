using System.Collections.Generic;
using UnityEngine;

namespace KingdomMod.SharedLib
{
    public static class GameExtensions
    {
        public static Color WithAlpha(this Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        public static T GetPayableOfType<T>() where T : Component
        {
            var payables = Managers.Inst.payables;
            if (!payables) return null;

            foreach (var obj in payables.AllPayables)
            {
                if (obj == null) continue;
                var comp = obj.GetComponent<T>();
                if (comp != null)
                    return comp;
            }

            return null;
        }

        public static List<T> GetPayablesOfType<T>() where T : Component
        {
            var result = new List<T>();
            var payables = Managers.Inst.payables;
            if (!payables) return result;

            foreach (var obj in payables.AllPayables)
            {
                if (obj == null) continue;
                var comp = obj.GetComponent<T>();
                if (comp != null)
                    result.Add(comp);
            }

            return result;
        }

        public static T GetPayableBlockerOfType<T>() where T : Component
        {
            var payables = Managers.Inst.payables;
            if (!payables) return null;

            foreach (var obj in payables._allBlockers)
            {
                if (obj == null) continue;
                var comp = obj.GetComponent<T>();
                if (comp != null)
                    return comp;
            }

            return null;
        }

        public static List<T> FindObjectsWithTagOfType<T>(string tagName)
        {
            var list = new List<T>();
            foreach (var obj in GameObject.FindGameObjectsWithTag(tagName))
            {
                if (obj == null) continue;
                var comp = obj.GetComponent<T>();
                if (comp != null)
                    list.Add(comp);
            }

            return list;
        }

        public static List<Character> FindCharactersOfType<T>()
        {
            var list = new List<Character>();
            var kingdom = Managers.Inst.kingdom;
            if (kingdom == null) return list;
            foreach (var character in kingdom._characters)
            {
                if (character == null) continue;
                if (character.GetComponent<T>() != null)
                    list.Add(character);
            }

            return list;
        }

        public static bool IsNetworkClient()
        {
            var router = NetworkBigBoss.Instance?.activeNetRouter;
            return router != null && router.IsClient();
        }

        /// <summary>
        /// Returns active scene components of type T as a fallback when Kingdom's internal lists
        /// are not populated on non-host online co-op clients (fixes #42).
        /// Never scans the scene in singleplayer or on the host.
        /// </summary>
        public static int GetUnitCount<T>(int kingdomListCount) where T : Component
        {
            if (kingdomListCount > 0 || !IsNetworkClient())
                return kingdomListCount;

            var found = UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None);
            return found?.Length ?? 0;
        }

        public static int GetArcherCount(ArcherType archerType)
        {
            var result = 0;
            var kingdomArchers = Managers.Inst?.kingdom?._archers;
            if (kingdomArchers != null && kingdomArchers.Count > 0)
            {
                foreach (var obj in kingdomArchers)
                {
                    if (obj == null) continue;
                    if (MatchesArcherType(obj, archerType))
                        result++;
                }
                return result;
            }

            if (!IsNetworkClient())
                return 0;

            // Fallback for non-host co-op clients where kingdom._archers is empty
            var sceneArchers = UnityEngine.Object.FindObjectsByType<Archer>(FindObjectsSortMode.None);
            if (sceneArchers != null)
            {
                foreach (var obj in sceneArchers)
                {
                    if (obj == null) continue;
                    if (MatchesArcherType(obj, archerType))
                        result++;
                }
            }

            return result;
        }

        private static bool MatchesArcherType(Archer obj, ArcherType archerType)
        {
            if (archerType == ArcherType.Free)
                return !obj.inGuardSlot && !obj.isKnightSoldier;
            if (archerType == ArcherType.GuardSlot)
                return obj.inGuardSlot;
            if (archerType == ArcherType.KnightSoldier)
                return obj.isKnightSoldier;
            return false;
        }

        public static int GetKnightCount(bool needsArmor)
        {
            var knightCount = 0;
            var kingdomKnights = Managers.Inst?.kingdom?._knights;
            if (kingdomKnights != null && kingdomKnights.Count > 0)
            {
                foreach (var knight in kingdomKnights)
                {
                    if (knight != null && knight._needsArmor == needsArmor)
                        knightCount++;
                }
                return knightCount;
            }

            if (!IsNetworkClient())
                return 0;

            // Fallback for non-host co-op clients where kingdom._knights is empty
            var sceneKnights = UnityEngine.Object.FindObjectsByType<Knight>(FindObjectsSortMode.None);
            if (sceneKnights != null)
            {
                foreach (var knight in sceneKnights)
                {
                    if (knight != null && knight._needsArmor == needsArmor)
                        knightCount++;
                }
            }

            return knightCount;
        }

        public enum ArcherType
        {
            Free,
            GuardSlot,
            KnightSoldier
        }
    }
}