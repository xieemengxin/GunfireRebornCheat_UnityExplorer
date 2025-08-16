//using DYPublic.Steamworks;
//using HarmonyLib;
//using MatchTogether;
//using SteamMatchTogether;
//using Steamworks;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GuGuMod.Mods.common
//{
//    class Lobby :BaseMod
//    {
       
//        [HarmonyPatch(typeof(SteamMatchTogetherComponent), "CreateLobby")]
//        public class CreateLobby
//        {

//            public static bool Prefix(SteamMatchTogetherComponent.CreateLobbyResult rltCallback, int maxLobbyMember)
//            {
//                BepInPluginLoader.Log.LogWarning($"CreateLobby  maxLobbyMember {maxLobbyMember} ");
//                maxLobbyMember = 16;
//                return true;
//            }
//        }


//        [HarmonyPatch(typeof(SteamMatchTogetherComponent), "SetLobbyInvisible")]
//        public class CreateLobSetLobbyInvisibleby
//        {

//            public static bool Prefix(CSteamID lobby, bool byFriend, bool bySearch)
//            {
            

//                BepInPluginLoader.Log.LogWarning($"SetLobbyInvisible  lobby {lobby.m_SteamID}   byFriend {byFriend}  bySearch {bySearch}");
//                byFriend = true;
//                bySearch = true;
//                return true;
//            }
//        }


//        [HarmonyPatch(typeof(SteamMatchTogetherComponent), "SetLobbyJoinable")]
//        public class SetLobbyJoinable
//        {

//            public static bool Prefix(CSteamID lobby, bool joinable)
//            {
               

//                BepInPluginLoader.Log.LogWarning($"SetLobbyJoinable  lobby {lobby.m_SteamID}   joinable {joinable} ");
//                joinable = true;
//                return true;
//            }
//        }


//        [HarmonyPatch(typeof(SteamMatchTogetherDrive), "ChangeMatchStep")]
//        public class ChangeMatchStep
//        {

//            public static bool Prefix(MatchStepType type)
//            {
//                BepInPluginLoader.Log.LogWarning($"切换MatchStep  MatchStepType {type}    ");

//                return true;
//            }
//        }



//        [HarmonyPatch(typeof(MatchStepTeaming), "StartMatch")]
//        public class MatchStepTeamingStartMatch
//        {

//            public static bool Prefix()
//            {
//                BepInPluginLoader.Log.LogWarning($"自己做房主等待队友：  StartMatch");

//                return true;
//            }
//        }


//        [HarmonyPatch(typeof(MatchStepTeaming), "LobbyMemberRefreshed")]
//        public class MatchStepTeamingLobbyMemberRefreshed
//        {

//            public static bool Prefix(Il2CppSystem.Collections.Generic.List<MatchMemberData> members)
//            {
//                BepInPluginLoader.Log.LogWarning($"自己做房主等待队友：  LobbyMemberRefreshed  当前队员数量 {members.Count} ");

//                return true;
//            }
//        }



//        [HarmonyPatch(typeof(SteamGameStatViewer), "UpdateGroupStat")]
//        public class SteamGameStatViewerLobbyUpdateGroupStat
//        {

//            public static bool Prefix(CSteamID lobby, int groupSize)
//            {
//                BepInPluginLoader.Log.LogWarning($"SteamGameStatViewer：  UpdateGroupStat  {groupSize} ");

//                return true;
//            }
//        }

//        [HarmonyPatch(typeof(SteamGameStatViewer), "OnNotify")]
//        public class SteamGameStatViewerLobbyOnNotify
//        {

//            public static bool Prefix(NotifyType notifyType)
//            {
//                BepInPluginLoader.Log.LogWarning($"SteamGameStatViewer：  OnNotify  {Enum.GetName(typeof(NotifyType), notifyType)} ");

//                return true;
//            }
//        }
//    }
//}
