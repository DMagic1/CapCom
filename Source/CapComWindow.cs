#region license
/*The MIT License (MIT)
CapComWindow - Primary interface for the addon

Copyright (c) 2015 DMagic

KSP Plugin Framework by TriggerAu, 2014: http://forum.kerbalspaceprogram.com/threads/66503-KSP-Plugin-Framework

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
*/
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CapCom.Framework;
using KSP.Localization;
using Contracts;
using Contracts.Agents;
using UnityEngine;
using ContractParser;
using ProgressParser;

using static GUIUtil;

namespace CapCom
{
	public class CapComWindow : CC_MBW
	{
		private List<progressInterval> intervalNodes = new List<progressInterval>();
		private List<progressStandard> standardNodes = new List<progressStandard>();
		private List<progressStandard> POInodes = new List<progressStandard>();
		private List<progressBodyCollection> bodyNodes = new List<progressBodyCollection>();
		private List<List<progressStandard>> bodySubNodes = new List<List<progressStandard>>();
		private int selectedProgress;
		private Agent progressAgency;

        private string[] intervalProgressTitles = new string[4];

        private string lblBriefing;
        private string lblOfferExpires;
        private string lblMissionDeadline;
        private string lblMissionDuration;
		private string lblMissionAccepted;
        private string lblMissionNotes;
        private string lblObjectives;
        private string lblRewards;
        private string lblRecord;
        private string lblContract;
        private string lblAgent;
		private string lblAdvance;
		private string lblCompletion;
		private string lblFailure;
		private string lblDecline;
		private string lblAgencyDescription;
		private string lblAgencyMentality;
        private string lblSortOptions;
        private string lblCancelContract;
		private string lblDeclineContract;
        private string lblConfirm;
		private string lblActiveContractsMax;
		private string lblActiveContracts;

        private string tabOffered;
        private string tabActive;
        private string tabCompleted;

        private List<contractContainer> activeContracts = new List<contractContainer>();
		private List<contractContainer> offeredContracts = new List<contractContainer>();
		private List<contractContainer> completedContracts = new List<contractContainer>();
		private List<contractContainer> currentContracts = new List<contractContainer>();
		private List<contractContainer> agentOfferedContracts = new List<contractContainer>();
		private List<contractContainer> agentActiveContracts = new List<contractContainer>();
		private List<contractContainer> selectedContracts = new List<contractContainer>();
		private contractContainer currentContract;
		private CapComSettingsWindow settings;

		private Vector2 cScroll, infoScroll;
		private int contractIndex;
		private int currentList;
		private bool controlLock;
		private bool showAgency;
		private bool multiSelectKeyDown;
		private bool resizing;
		private bool dropdown, warnDecline, warnCancel, sortMenu;
		private Rect ddRect;
		private float dH, dragStart;
		private int maxContracts;

		private int CCOne;
		private int CCTwo;
		private int CCThree;
		private bool CCRefreshSet;

		private const int refreshTime = 1800;
		private int timer;
		private bool timerRunning;
		private ScenarioModule ccScenario;
		private const string ccPendingRefreshName = "ResetGenerationFailure";

		private const string lockID = "CapCom_LockID";

		protected override void Awake()
		{
			base.Awake();

            WindowRect = new Rect(70, 100, 840, 600);
			WindowCaption = Localizer.Format("#CapCom_MainWindowCaption");
			WindowOptions = new GUILayoutOption[3] { GUILayout.Width(840), GUILayout.Height(300), GUILayout.MaxHeight(Screen.height) };
			WindowStyle = CapComSkins.newWindowStyle;
			Visible = false;
			DragEnabled = true;
			ClampToScreen = true;
			ClampToScreenOffset = new RectOffset(-650, -650, -300, -300);
			TooltipMouseOffset = new Vector2d(-10, -25);

            intervalProgressTitles[0] = Localizer.Format("#CapCom_Progress_AltitudeRecords");
            intervalProgressTitles[1] = Localizer.Format("#CapCom_Progress_SpeedRecords");
            intervalProgressTitles[2] = Localizer.Format("#CapCom_Progress_DistanceRecords");
            intervalProgressTitles[3] = Localizer.Format("#CapCom_Progress_DepthRecords");

            lblBriefing = Localizer.Format("#autoLOC_266514"); //Briefing:
            lblOfferExpires = Localizer.Format("#autoLOC_266526") + ":"; //Expires
            lblMissionDeadline = Localizer.Format("#autoLOC_266530") + ":"; //Deadline
            lblMissionDuration = Localizer.Format("#autoLOC_266534") + ":"; //Duration
			lblMissionAccepted = Localizer.Format("#autoLOC_266539") + ":"; //Accepted
            lblContract = Localizer.Format("#autoLOC_468078").Replace("<color=#DB8310>", "").Replace("</color>", "").Replace("\n", ""); //Contract:
            lblObjectives = Localizer.Format("#autoLOC_266553"); //Objectives:
            lblRewards = Localizer.Format("#autoLOC_266566"); //Rewards:
            lblAdvance = Localizer.Format("#autoLOC_266649") + ":"; //Advance
            lblCompletion = Localizer.Format("#autoLOC_266651") + ":"; //Completion
            lblFailure = Localizer.Format("#autoLOC_266653") + ":"; //Failure
            lblDecline = Localizer.Format("#autoLOC_266656") + ":"; //Decline

            lblAgent = Localizer.Format("#autoLOC_468001").Replace("<color=#DB8310>", "").Replace("</color>", "").Replace("\n", ""); //Agent:
            lblAgencyDescription = Localizer.Format("#autoLOC_264163").Replace("<color=#DB8310>", "").Replace("</color>", "").Replace("\n", ""); //Description:
            lblAgencyMentality = Localizer.Format("#autoLOC_264172").Replace("<color=#DB8310>", "").Replace("</color>", "").Replace("\n", ""); //Mentality:
            lblActiveContractsMax = Localizer.Format("#autoLOC_468173").Replace("<color=#DB8310>", "").Replace("</color>", ""); //Active Contracts: <<1>>\t[Max: <<2>>]
            lblActiveContracts = Localizer.Format("#autoLOC_468177").Replace("<color=#DB8310>", "").Replace("</color>", ""); //Active Contracts: <<1>>

            lblMissionNotes = Localizer.Format("#CapCom_MissionNotes");
            lblRecord = Localizer.Format("#CapCom_Record");
            lblSortOptions = Localizer.Format("#CapCom_SortOptions");
			lblCancelContract = Localizer.Format("#CapCom_CancelContract"); //Cancel Contract?
			lblDeclineContract = Localizer.Format("#CapCom_DeclineContract"); //Decline Contract?
			lblConfirm = Localizer.Format("#CapCom_Confirm");

            tabActive = Localizer.Format("#autoLOC_900336"); //Active
            tabOffered = Localizer.Format("#autoLOC_900337"); //Offered
            tabCompleted = Localizer.Format("#autoLOC_900703"); //Archives

            currentList = 0;

			progressAgency = getWorldsFirst();

			InputLockManager.RemoveControlLock(lockID);
		}

		private Agent getWorldsFirst()
		{
			Agent a = AgentList.Instance.GetAgent("Kerbin World-Firsts Record-Keeping Society");

			if (a == null)
				a = AgentList.Instance.GetAgentRandom();

			return a;
		}

		protected override void Start()
		{
			base.Start();

			WindowRect.x = CapCom.Settings.windowPosX;
			WindowRect.y = CapCom.Settings.windowPosY;
            WindowRect.height = CapCom.Settings.windowHeight;
            TooltipsEnabled = CapCom.Settings.tooltipsEnabled;
			Scale = CapCom.Settings.windowScale;

			maxContracts = getMaxContracts();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();

            CapCom.Settings.windowPosX = WindowRect.x;
			CapCom.Settings.windowPosY = WindowRect.y;
            CapCom.Settings.windowHeight = WindowRect.height;
            CapCom.Settings.Save();
		}

		private int getMaxContracts()
		{
			return GameVariables.Instance.GetActiveContractsLimit(ScenarioUpgradeableFacilities.GetFacilityLevel(SpaceCenterFacility.MissionControl));
		}

		private int getMaxContracts(Contract.ContractPrestige p)
		{
			return CapComReflection.prestigeLimits(p);
		}

		protected override void onVisible()
		{
			if (!CapComReflection.CCLoaded)
				return;

			if (CCRefreshSet)
				return;

			CCRefreshSet = true;
			ccRefresh();
		}

		protected override void Update()
		{
			if (timerRunning)
			{
				timer++;

				if (timer >= refreshTime)
					timerRunning = false;
			}

			if (!Visible)
				return;

			if (!CapCom.Settings.useShortcuts)
				return;

			Vector2 mousePos = Input.mousePosition;
			mousePos.y = Screen.height - mousePos.y;
			if (WindowRect.Contains(mousePos))
			{
				multiSelectKeyDown = Input.GetKey(CapCom.Settings.multiSelect);

				if (Input.GetKeyDown(CapCom.Settings.scrollUp))
				{
					if (currentContract == null)
						selectContract(currentContracts.Count - 1);
					else if (contractIndex > 0)
						selectContract(contractIndex - 1);
					else
						selectContract(currentContracts.Count - 1);
				}
				if (Input.GetKeyDown(CapCom.Settings.scrollDown))
				{
					if (currentContract == null)
						selectContract(0);
					else if (contractIndex >= currentContracts.Count - 1)
						selectContract(0);
					else
						selectContract(contractIndex + 1);
				}
				if (Input.GetKeyDown(CapCom.Settings.listRight))
				{
					if (currentList < 2)
						currentList += 1;
					else
						currentList = 0;

					sortContracts();

					selectContract(0);
				}
				if (Input.GetKeyDown(CapCom.Settings.listLeft))
				{
					if (currentList > 0)
						currentList -= 1;
					else
						currentList = 2;

					sortContracts();

					selectContract(0);
				}

				if (!CapCom.Settings.acceptDeclineKeys)
					return;

				if (dropdown)
					return;

				if (Input.GetKeyDown(CapCom.Settings.accept))
				{
					if (currentContract == null)
						return;

					if (HighLogic.LoadedSceneIsEditor)
						return;

					if (currentList != 0)
						return;

					acceptContract();
				}
				if (Input.GetKeyDown(CapCom.Settings.cancel))
				{
					if (currentContract == null)
						return;

					if (HighLogic.LoadedSceneIsEditor)
						return;

					if (currentList == 0)
					{
						if (!CapCom.Settings.forceDecline && !selectedContracts.Any(c => c.CanBeDeclined))
							return;

						if (CapCom.Settings.showDeclineWarning)
						{
							dropdown = true;
							warnDecline = true;
						}
						else
							declineContract();
					}
					else if (currentList == 1)
					{
						if (!CapCom.Settings.forceCancel && !selectedContracts.Any(c => c.CanBeCancelled))
							return;

						if (CapCom.Settings.showCancelWarning)
						{
							dropdown = true;
							warnCancel = true;
						}
						else
							cancelContract();
					}
				}
			}
		}

		public void refreshContracts(bool setContract)
		{
			if (CapCom.Instance == null)
				LogFormatted("CapCom Instance Not Loaded; Something Went Wrong Here...");

			if (CapComReflection.CCLoaded)
				contractParser.RefreshCCOfferedContracts();

			activeContracts = contractParser.getActiveContracts;
			offeredContracts = contractParser.getOfferedContracts;
			completedContracts = contractParser.getCompletedContracts;

			sortContracts();

			if (setContract)
				selectContract(0);
		}

		private void sortContracts()
		{
			switch (currentList)
			{
				case 0:
					sortContracts(offeredContracts);
					break;
				case 1:
					sortContracts(activeContracts);
					break;
				case 2:
					sortContracts(completedContracts);
					break;
				case 3:
					updateProgress();
					break;
			}
		}

		private void sortContracts(List<contractContainer> ccList)
		{
			switch (CapCom.Settings.sortMode)
			{
				case 0:
					ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.Root.Prestige.CompareTo(b.Root.Prestige), a.Title.CompareTo(b.Title)));
					break;
				case 1:
					ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.TotalReward.CompareTo(b.TotalReward), a.Title.CompareTo(b.Title)));
					break;
				case 2:
					ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.TotalSciReward.CompareTo(b.TotalSciReward), a.Title.CompareTo(b.Title)));
					break;
				case 3:
					ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.TotalRepReward.CompareTo(b.TotalRepReward), a.Title.CompareTo(b.Title)));
					break;
				case 4:
					ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.RootAgent.Name.CompareTo(b.RootAgent.Name), a.Title.CompareTo(b.Title)));
					break;
				case 5:
					ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.TargetPlanet.CompareTo(b.TargetPlanet), a.Title.CompareTo(b.Title)));
					break;
				case 6:
					switch (currentList)
					{
						case 0:
							ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.Expire.CompareTo(b.Expire), a.Title.CompareTo(b.Title)));
							break;
						case 1:
							ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.Deadline.CompareTo(b.Deadline), a.Title.CompareTo(b.Title)));
							break;
						case 2:
							ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.Finished.CompareTo(b.Finished), a.Title.CompareTo(b.Title)));
							break;
						default:
							break;
					}
					break;
				default:
					ccList.Sort((a, b) => RUIutils.SortAscDescPrimarySecondary(CapCom.Settings.ascending, a.Root.Prestige.CompareTo(b.Root.Prestige), a.Title.CompareTo(b.Title)));
					break;
			}

			currentContracts = ccList;
		}

		public void updateProgress()
		{
			intervalNodes = progressParser.getAllIntervalNodes;
			standardNodes = progressParser.getAllStandardNodes;
			POInodes = progressParser.getAllPOINodes;
			bodyNodes = progressParser.getAllBodyNodes;

			bodySubNodes = new List<List<progressStandard>>(bodyNodes.Count);

			for (int i = 0; i < bodyNodes.Count; i++)
			{
				bodySubNodes.Add(bodyNodes[i].getAllNodes);
			}
		}

		private void unlockControls()
		{
			switch (HighLogic.LoadedScene)
			{
				case GameScenes.TRACKSTATION:
				case GameScenes.SPACECENTER:
				case GameScenes.FLIGHT:
					InputLockManager.RemoveControlLock(lockID);
					controlLock = false;
					break;
				case GameScenes.EDITOR:
					EditorLogic.fetch.Unlock(lockID);
					controlLock = false;
					break;
				default:
					break;
			}
		}

		protected override void DrawWindowPre(int id)
		{
			//Prevent click through from activating part options
			if (HighLogic.LoadedSceneIsFlight)
			{
				Vector2 mousePos = Input.mousePosition;
				mousePos.y = Screen.height - mousePos.y;
				if (WindowRect.Contains(mousePos) && GUIUtility.hotControl == 0 && Input.GetMouseButton(0))
				{
					foreach (var window in GameObject.FindObjectsOfType(typeof(UIPartActionWindow)).OfType<UIPartActionWindow>().Where(p => p.Display == UIPartActionWindow.DisplayType.Selected))
					{
						window.enabled = false;
						window.displayDirty = true;
					}
				}
				else if (WindowRect.Contains(mousePos) && !controlLock)
				{
					InputLockManager.SetControlLock(ControlTypes.CAMERACONTROLS, lockID);
					controlLock = true;
				}
				else if (!WindowRect.Contains(mousePos) && controlLock)
					unlockControls();
			}

			//Lock space center click through
			if (HighLogic.LoadedScene == GameScenes.SPACECENTER)
			{
				Vector2 mousePos = Input.mousePosition;
				mousePos.y = Screen.height - mousePos.y;
				if (WindowRect.Contains(mousePos) && !controlLock)
				{
					InputLockManager.SetControlLock(ControlTypes.CAMERACONTROLS | ControlTypes.KSC_FACILITIES | ControlTypes.KSC_UI, lockID);
					controlLock = true;
				}
				else if (!WindowRect.Contains(mousePos) && controlLock)
					unlockControls();
			}

			//Lock tracking scene click through
			if (HighLogic.LoadedScene == GameScenes.TRACKSTATION)
			{
				Vector2 mousePos = Input.mousePosition;
				mousePos.y = Screen.height - mousePos.y;
				if (WindowRect.Contains(mousePos) && !controlLock)
				{
					InputLockManager.SetControlLock(ControlTypes.CAMERACONTROLS | ControlTypes.TRACKINGSTATION_ALL, lockID);
					controlLock = true;
				}
				else if (!WindowRect.Contains(mousePos) && controlLock)
					unlockControls();
			}

			//Lock editor click through
			if (HighLogic.LoadedSceneIsEditor)
			{
				Vector2 mousePos = Input.mousePosition;
				mousePos.y = Screen.height - mousePos.y;
				if (WindowRect.Contains(mousePos) && !controlLock)
				{
					EditorLogic.fetch.Lock(true, true, true, lockID);
					controlLock = true;
				}
				else if (!WindowRect.Contains(mousePos) && controlLock)
					unlockControls();
			}

			if (!dropdown)
			{
				warnCancel = false;
				warnDecline = false;
				sortMenu = false;
			}
		}

		protected override void DrawWindow(int id)
		{
			drawVersion(id);
			closeButton(id);

			if (CapComReflection.CCLoaded)
				ccRefresh(id);

			GUILayout.Space(10);
			GUILayout.BeginHorizontal();
				GUILayout.BeginVertical();
					menuBar(id);
					GUILayout.Space(40);
					contractTabs(id);
					contractList(id);
				GUILayout.EndVertical();
				GUILayout.Space(10);
				GUILayout.BeginVertical();
					currentContractControls(id);
					GUILayout.Space(10);
					currentContractHeader(id);
					if (showAgency)
						currentAgentInfo(id);
					else if (currentList == 3)
						currentProgressRecord(id);
					else
						currentContractInfo(id);
				GUILayout.EndVertical();
				GUILayout.Space(10);
			GUILayout.EndHorizontal();
			GUILayout.Space(10);

			dropDown(id);
			rescaleHandle(id);
		}

		protected override void DrawWindowPost(int id)
		{
			if (dropdown && Event.current.type == EventType.MouseDown && !ddRect.Contains(Event.current.mousePosition))
			{
				dropdown = false;
			}
		}

		private void drawVersion(int id)
		{
			Rect r = new Rect(6, 0, 50, 18);
			GUI.Label(r, CapCom.Version, CapComSkins.smallText);
		}

		private void closeButton(int id)
		{
			Rect r = new Rect(WindowRect.width - 60, 1, 24, 24);
			if (GUI.Button(r, new GUIContent(CapComSkins.settingsIcon, Localizer.Format("#CapCom_SettingsTooltip")), CapComSkins.textureButton))
			{
				if (settings == null)
					settings = gameObject.AddComponent<CapComSettingsWindow>();
				settings.Visible = !settings.Visible;
			}

			r.x += 32;
			r.width = r.height = 22;

			if (GUI.Button(r, "X", CapComSkins.textureButton))
			{
				unlockControls();
				Visible = false;
			}
		}

		private void ccRefresh(int id)
		{
			Rect r = new Rect(590, 5, 90, 30);

            if (GUI.Button(r, new GUIContent("CC Refresh", "Refresh Contract Configurator Offers" + (timerRunning ? string.Format("\nTime Remaining: {0}s", (refreshTime - timer) / 60) : "")), CapComSkins.textureButton))
            {
                if (timerRunning && timer < refreshTime)
                    return;

                ccRefresh();
            }
        }

		private void ccRefresh()
		{
			int max = getMaxContracts();
			CCOne = Math.Min(getMaxContracts(Contract.ContractPrestige.Trivial), max);
			CCTwo = Math.Min(getMaxContracts(Contract.ContractPrestige.Significant), max);
			CCThree = Math.Min(getMaxContracts(Contract.ContractPrestige.Exceptional), max);

			if (ccScenario == null)
			{
				List<ScenarioModule> scenarios = ScenarioRunner.GetLoadedModules();

				int l = scenarios.Count;

				LogFormatted("Searching For Contract Configurator Scenario Module...");

				for (int i = 0; i < l; i++)
				{
					ScenarioModule mod = scenarios[i];

					if (mod == null)
						continue;

					if (mod.ClassName == "ContractPreLoader")
					{
						LogFormatted("Contract Configurator Scenario Module Loaded");

						ccScenario = mod;
						break;
					}
				}
			}

			if (ccScenario == null)
				return;

			timer = 0;
			timerRunning = true;

			try
			{
				ccScenario.GetType().InvokeMember(ccPendingRefreshName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreReturn | BindingFlags.InvokeMethod, null, ccScenario, null);
			}
			catch (Exception e)
			{
				Debug.LogWarning("[CapCom] Error in refreshing Contract Configurator contract list\nit may be necessary to return to the Space Center to update the list\n" + e);
				timerRunning = false;
			}
		}

		private void menuBar(int id)
		{
			Rect r = new Rect(90, 0, 380, 20);

            string labelText = "";
            maxContracts = getMaxContracts();

            if (CapComReflection.CCLoaded)
            {
                r.x = 70;
                var activeContracts = ContractSystem.Instance.Contracts
                    .Where(a => a.ContractState == Contract.State.Active && !a.AutoAccept);

                int trivial = activeContracts.Count(a => a.Prestige == Contract.ContractPrestige.Trivial);
                int significant = activeContracts.Count(a => a.Prestige == Contract.ContractPrestige.Significant);
                int exceptional = activeContracts.Count(a => a.Prestige == Contract.ContractPrestige.Exceptional);

                string counts = string.Format("{0}/{1}/{2}", trivial, significant, exceptional);

                labelText = Localizer.Format(lblActiveContractsMax, counts, maxContracts);
            }
            else
            {
                int activeCount = ContractSystem.Instance.GetActiveContractCount();

                if (maxContracts < 1000000)
                {
                    labelText = Localizer.Format(lblActiveContractsMax, activeCount, maxContracts);
                }
                else
                {
                    labelText = Localizer.Format(lblActiveContracts, activeCount);
                }
            }

            GUI.Label(r, labelText, CapComSkins.headerText);

            r = new Rect(18, 22, 48, 40);
			Rect t = new Rect(-5, 20, 66, 44);

            string sortByDifficultyTooltip = Localizer.Format("#CapCom_SortByDifficulty");

            if (GUI.Button(t, new GUIContent("", sortByDifficultyTooltip), CapCom.Settings.sortMode == 0 ? CapComSkins.toggleOnButton : CapComSkins.toggleOffButton))
			{
				CapCom.Settings.sortMode = 0;
				CapCom.Settings.Save();
				sortContracts();
			}

			GUI.DrawTexture(r, CapComSkins.sortStars);

			r.x += 62;
			r.y -= 2;
			t.x += 66;
			t.width = 69;

            string sortByRewardsTooltip = Localizer.Format("#CapCom_SortByRewards");

            if (GUI.Button(t, new GUIContent("", sortByRewardsTooltip), CapCom.Settings.sortMode == 1 || CapCom.Settings.sortMode == 2 || CapCom.Settings.sortMode == 3 ? CapComSkins.toggleOnButton : CapComSkins.toggleOffButton))
			{
				dropdown = !dropdown;
				sortMenu = !sortMenu;
			}

			r.y += 18;
			r.height = 24;
			r.width = 24;
			if (CapCom.Settings.sortMode == 1)
			{
				GUI.DrawTexture(r, CapComSkins.repRed);
			}
			else
			{
				GUI.DrawTexture(r, CapComSkins.fundsGreen);
			}

			r.x += 28;

			GUI.DrawTexture(r, CapCom.Settings.sortMode == 2 ? CapComSkins.repRed : CapComSkins.science);

			r.x -= 20;
			r.y -= 16;
			r.width = 34;
			r.height = 34;
			if (CapCom.Settings.sortMode == 0 || CapCom.Settings.sortMode == 4 || CapCom.Settings.sortMode == 5 || CapCom.Settings.sortMode == 6)
			{
				r.height = 24;
				r.width = 24;
				r.y += 4;
				r.x += 4;
				GUI.DrawTexture(r, CapComSkins.repRed);
				r.y -= 4;
				r.x -= 4;
			}
			else if (CapCom.Settings.sortMode == 1)
			{
				GUI.DrawTexture(r, CapComSkins.fundsGreen);
			}
			else if (CapCom.Settings.sortMode == 2)
			{
				GUI.DrawTexture(r, CapComSkins.science);
			}
			else
			{
				GUI.DrawTexture(r, CapComSkins.repRed);
			}

			r.x += 65;
			r.width = 56;
			r.height = 42;
			t.x += 70;
			t.width = 74;

            string sortByAgencyTooltip = Localizer.Format("#CapCom_SortByAgency");

            if (GUI.Button(t, new GUIContent("", sortByAgencyTooltip), CapCom.Settings.sortMode == 4 ? CapComSkins.toggleOnButton : CapComSkins.toggleOffButton))
			{
				CapCom.Settings.sortMode = 4;
				CapCom.Settings.Save();
				sortContracts();
			}

			GUI.DrawTexture(r, CapComSkins.flagTex);

			GUI.DrawTexture(r, CapComSkins.currentFlag);

			r.x += 74;
			r.width = 52;
			r.height = 40;
			t.x += 76;
			t.width = 69;

            string sortByTargetBodyTooltip = Localizer.Format("#CapCom_SortByTargetBody");

            if (GUI.Button(t, new GUIContent("", sortByTargetBodyTooltip), CapCom.Settings.sortMode == 5 ? CapComSkins.toggleOnButton : CapComSkins.toggleOffButton))
			{
				CapCom.Settings.sortMode = 5;
				CapCom.Settings.Save();
				sortContracts();
			}

			GUI.DrawTexture(r, CapComSkins.sortPlanet);

			r.x += 69;
			r.width = 36;
			r.height = 40;
			t.x += 69;
			t.width = 56;

            string sortByTimeRemainingTooltip = Localizer.Format("#CapCom_SortByTimeRemaining");

            if (GUI.Button(t, new GUIContent("", sortByTimeRemainingTooltip), CapCom.Settings.sortMode == 6 ? CapComSkins.toggleOnButton : CapComSkins.toggleOffButton))
			{
				CapCom.Settings.sortMode = 6;
				CapCom.Settings.Save();
				sortContracts();
			}

			GUI.DrawTexture(r, CapComSkins.sortTime);

			r.x = 337;
			r.y = 30;
			r.width = 30;
			r.height = 25;

            string sortOrderTooltip = Localizer.Format("#CapCom_SortOrderTooltip");

            if (GUI.Button(r, new GUIContent(CapCom.Settings.ascending ? CapComSkins.orderAsc : CapComSkins.orderDesc, sortOrderTooltip), CapComSkins.textureButton))
			{
				CapCom.Settings.ascending = !CapCom.Settings.ascending;
				CapCom.Settings.Save();
				sortContracts();
			}
		}

		private void contractTabs(int id)
		{
            string progressTooltip = Localizer.Format("#CapCom_Tab_ProgressTooltip");

            GUILayout.BeginHorizontal();
				if (dropdown)
				{
					GUILayout.Label(tabOffered, listStyle(0), GUILayout.Width(105), GUILayout.Height(32));
					GUILayout.Label(tabActive, listStyle(1), GUILayout.Width(105), GUILayout.Height(32));
					GUILayout.Label(tabCompleted, listStyle(2), GUILayout.Width(105), GUILayout.Height(32));

					Rect r = GUILayoutUtility.GetLastRect();

					GUILayout.Space(36);

					r.x += r.width + 4;
					r.width = 32;
					r.height = 32;

					GUIContent content = new GUIContent(
						currentList == 3 ? CapComSkins.progressIconOn : CapComSkins.progressIconOff,
						progressTooltip
					);

					GUI.Label(r, content, listStyle(3));
				}
				else
				{
					if (GUILayout.Button(tabOffered, listStyle(0), GUILayout.Width(105), GUILayout.Height(32)))
					{
						if (currentList != 0)
						{
							currentList = 0;
							sortContracts();

							selectContract(0);
						}
					}

					if (GUILayout.Button(tabActive, listStyle(1), GUILayout.Width(105), GUILayout.Height(32)))
					{
						if (currentList != 1)
						{
							currentList = 1;
							sortContracts();

							selectContract(0);
						}
					}

					if (GUILayout.Button(tabCompleted, listStyle(2), GUILayout.Width(105), GUILayout.Height(32)))
					{
						if (currentList != 2)
						{
							currentList = 2;
							sortContracts();

							selectContract(0);
						}
					}

					Rect r = GUILayoutUtility.GetLastRect();

					GUILayout.Space(36);

					r.x += r.width + 4;
					r.width = 32;
					r.height = 32;

                GUIContent content = new GUIContent(currentList == 3 ? CapComSkins.progressIconOn : CapComSkins.progressIconOff, progressTooltip);

                if (GUI.Button(r, content, listStyle(3)))
                {
						if (currentList != 3)
						{
							currentList = 3;
							updateProgress();
						}
					}
				}
			GUILayout.EndHorizontal();
		}

		private void contractList(int id)
		{
			cScroll = GUILayout.BeginScrollView(cScroll, false, true, GUILayout.Width(365));

			if (currentList == 3)
			{
				int l = intervalNodes.Count;

				for (int i = 0; i < l; i++)
				{
					progressInterval p = intervalNodes[i];

					if (p == null)
						continue;

					if (p.Interval <= 1)
						continue;

					drawContractTitleBar(intervalProgressTitles[i], selectedProgress == i, i, progressAgency.LogoScaled);
				}

				if (progressParser.AnyStandard)
				{
					drawContractTitleBar(Localizer.Format("#CapCom_Progress_StandardRecords"), selectedProgress == 4, 4, progressAgency.LogoScaled);
				}

				if (progressParser.AnyPOI)
				{
					drawContractTitleBar(Localizer.Format("#CapCom_Progress_POIRecords"), selectedProgress == 5, 5, progressAgency.LogoScaled);
				}

				int b = bodyNodes.Count;
				string bodyName;
				string progressOnBodyTitle;

                for (int i = 0; i < b; i++)
				{
					progressBodyCollection p = bodyNodes[i];

					if (p == null)
						continue;

					if (!p.IsReached)
						continue;

					bodyName = Localizer.Format(p.Body.displayName.LocalizeBodyName());
                    progressOnBodyTitle = string.Format(Localizer.Format("#CapCom_Progress_BodyRecords", bodyName));

                    drawContractTitleBar(progressOnBodyTitle, selectedProgress == (i + 6), (i + 6), progressAgency.LogoScaled);
                }
			}
			else
			{
				int c = currentContracts.Count;

				for (int i = 0; i < c; i++)
				{
					if (currentContracts[i] == null)
						continue;

					drawContractTitleBar(currentContracts[i].Title, selectedContracts.Contains(currentContracts[i]), i, currentContracts[i].RootAgent.LogoScaled, true, currentContracts[i].Root.Prestige);
				}
			}
			GUILayout.EndScrollView();
		}

		private void drawContractTitleBar(string title, bool selected, int index, Texture2D logo, bool contract = false, Contract.ContractPrestige prestige = Contract.ContractPrestige.Trivial)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Space(75);
			if (dropdown)
			{
				GUILayout.Label(title, selected ? CapComSkins.titleButtonActive : CapComSkins.titleButton, GUILayout.Width(270), GUILayout.Height(46));
			}
			else
			{
				if (GUILayout.Button(title, selected ? CapComSkins.titleButtonActive : CapComSkins.titleButton, GUILayout.Width(270), GUILayout.Height(46)))
				{
					if (contract)
					{
						selectContract(index, multiSelectKeyDown);
						showAgency = false;
					}
					else
					{
						selectProgress(index);
					}
				}
			}
			Rect r = GUILayoutUtility.GetLastRect();
			GUILayout.EndHorizontal();
			GUILayout.Space(-4);

			r.width = 69;
			r.x -= 69;
			r.height = 46;
			if (!dropdown)
			{
				if (GUI.Button(r, "", CapComSkins.iconButton))
				{
					if (contract)
					{
						selectContract(index, multiSelectKeyDown);
						showAgency = false;
					}
					else
					{
						selectProgress(index);
					}
				}
			}
			GUI.DrawTexture(r, selected ? CapComSkins.titleButtonOnLeft : CapComSkins.titleButtonOffLeft);
			r.x += 10;
			r.y += 3;
			r.width = 58;
			r.height = 40;
			if (logo != null)
				GUI.DrawTexture(r, logo);
			r.width = 11;
			r.height = 40;
			r.x += 307;
            if (currentList != 3)
                GUI.DrawTexture(r, contractPrestigeIcon(prestige));
		}

		private void currentContractControls(int id)
		{
			if (currentList == 3)
				return;

			if (HighLogic.LoadedSceneIsEditor)
				return;

			if (currentContract == null)
				return;

			if (currentContract.Root.ContractState == Contract.State.Offered)
			{
				Rect r = new Rect(WindowRect.width - 60, 35, 44, 44);

				bool active = true;

				if (CapComReflection.CCLoaded)
					active = CapComReflection.canAccept(currentContract.Root);
				else
					active = !CapCom.Settings.activeLimit || ContractSystem.Instance.GetActiveContractCount() < maxContracts;

				string acceptTooltip = Localizer.Format("#autoLOC_900693"); //Accept Contract

                if (GUI.Button(r, new GUIContent("", acceptTooltip), active ? CapComSkins.acceptButton : CapComSkins.acceptButtonGreyed))
				{
					if (active)
						acceptContract();
				}

				r.y += 65;

				string declineTooltip = Localizer.Format("#autoLOC_900700"); //Decline Contract

                if (GUI.Button(r, new GUIContent("", declineTooltip), CapCom.Settings.forceDecline || selectedContracts.Any(c => c.CanBeDeclined) ? CapComSkins.declineButton : CapComSkins.declineButtonGreyed))
				{
					if (CapCom.Settings.forceDecline || selectedContracts.Any(c => c.CanBeDeclined))
					{
						if (CapCom.Settings.showDeclineWarning)
						{
							dropdown = true;
							warnDecline = true;
						}
						else
							declineContract();
					}
				}
			}
			else if (currentContract.Root.ContractState == Contract.State.Active)
			{
				Rect r = new Rect(WindowRect.width - 60, 100, 44, 44);

				string cancelTooltip = Localizer.Format("#autoLOC_7001222"); //Cancel Contract

                if (GUI.Button(r, new GUIContent("", cancelTooltip), CapCom.Settings.forceCancel || selectedContracts.Any(c => c.CanBeCancelled) ? CapComSkins.cancelButton : CapComSkins.cancelButtonGreyed))
				{
					if (CapCom.Settings.forceCancel || selectedContracts.Any(c => c.CanBeCancelled))
					{
						if (CapCom.Settings.showCancelWarning)
						{
							dropdown = true;
							warnCancel = true;
						}
						else
							cancelContract();
					}
				}
			}
		}

		private void currentContractHeader(int id)
		{
            if (currentContract == null && currentList != 3)
				return;

			Agent a = currentList == 3 ? progressAgency : currentContract.RootAgent;
			string title = currentList == 3 ? progressTitle(selectedProgress) : currentContract.Title;

			Rect r = new Rect(370, 33, 160, 106);

			if (GUI.Button(r, "", CapComSkins.iconButton))
			{
				showAgency = !showAgency;
				agentOfferedContracts.Clear();
				agentActiveContracts.Clear();
				foreach (contractContainer c in offeredContracts)
				{
					if (c.RootAgent == a)
					{
						if (c == currentContract)
							continue;

						agentOfferedContracts.Add(c);
					}
				}
				foreach (contractContainer c in activeContracts)
				{
					if (c.RootAgent == a)
					{
						if (c == currentContract)
							continue;

						agentActiveContracts.Add(c);
					}
				}
			}
			GUI.DrawTexture(r, CapComSkins.flagTex);
			r.x += 4;
			r.y += 5;
			r.width = 152;
			r.height = 95;
			if (a.Logo != null)
				GUI.DrawTexture(r, a.Logo);

			GUILayout.BeginHorizontal();
				GUILayout.Space(180);
				GUILayout.BeginVertical();
					GUILayout.Space(-16);
					GUILayout.Label(currentList == 3 ? lblRecord : lblContract, CapComSkins.headerText, GUILayout.Width(80));
					r = GUILayoutUtility.GetLastRect();
					r.y -= 4;
					r.x += 100;
					r.width = 60;
					r.height = 16;
					if (currentList != 3) // Only show prestige icon for contracts not records
						GUI.DrawTexture(r, contractPrestigeIcon(currentContract.Root.Prestige, false));
					GUILayout.Space(-8);
					GUILayout.Label(title, CapComSkins.titleText, GUILayout.Width(260));
					GUILayout.Space(-6);
					GUILayout.Label(lblAgent, CapComSkins.headerText, GUILayout.Width(80));
					GUILayout.Space(-8);
			        GUILayout.Label(Localizer.Format(a.Title), CapComSkins.titleText, GUILayout.Width(260));
					if (currentList != 3) // Only show rewards for contracts not records
					{
						GUILayout.Space(-6);
						GUILayout.Label(lblRewards, CapComSkins.headerText, GUILayout.Width(260));
						GUILayout.Space(-6);
						sizedContent(currentContract.TotalReward.ToString("N0"), currentContract.TotalSciReward.ToString("N0"), currentContract.TotalRepReward.ToString("N0"), TransactionReasons.ContractReward);
					}
				GUILayout.EndVertical();
			GUILayout.EndHorizontal();
		}

		private void currentProgressRecord(int id)
		{
			GUILayout.Space(20);

			infoScroll = GUILayout.BeginScrollView(infoScroll, GUILayout.Width(500));

			if (selectedProgress >= 0 && selectedProgress <= 3)
			{
				drawIntervalNode(selectedProgress);
			}
			else if (selectedProgress == 4)
			{
				drawStandardNodes();
			}
			else if (selectedProgress == 5)
			{
				drawPOINodes();
			}
			else if (selectedProgress >= 6)
			{
				drawBodyNode(selectedProgress - 6);
			}

			GUILayout.EndScrollView();
		}

		private void currentContractInfo(int id)
		{
			if (currentContract == null)
				return;

            string prestigeText = "";
            switch (currentContract.Root.Prestige)
            {
                case Contract.ContractPrestige.Trivial:
                    prestigeText = Localizer.Format("#autoLOC_900387"); // Trivial
                    break;
                case Contract.ContractPrestige.Significant:
                    prestigeText = Localizer.Format("#autoLOC_900388"); // Significant
                    break;
                case Contract.ContractPrestige.Exceptional:
                    prestigeText = Localizer.Format("#autoLOC_900390"); // Exceptional
                    break;
            }

            GUILayout.Space(10);

			infoScroll = GUILayout.BeginScrollView(infoScroll, GUILayout.Width(500));

            GUILayout.Label(lblBriefing, CapComSkins.headerText, GUILayout.Width(80));

            if (!CapCom.Settings.hideBriefing)
			{
				GUILayout.Label(currentContract.Briefing, CapComSkins.briefingText);
			}

			GUILayout.Label(currentContract.Root.Synopsys, CapComSkins.synopsisText);

            GUILayout.BeginVertical();
            if (currentContract.Root.ContractState == Contract.State.Offered)
			{
                // Offer Expires
                GUILayout.BeginHorizontal();
				    GUILayout.Label(lblOfferExpires, CapComSkins.headerText, GUILayout.ExpandWidth(false));
					GUILayout.Label(KSPUtil.PrintDateDeltaCompact((int)(currentContract.Root.DateExpire - Planetarium.fetch.time), true, true), CapComSkins.timerText);
				GUILayout.EndHorizontal();

				// Mission Deadline or Duration
				GUILayout.BeginHorizontal();
                if (currentContract.Root.DateDeadline != 0)
					{
						GUILayout.Label(lblMissionDeadline, CapComSkins.headerText, GUILayout.ExpandWidth(false));
						GUILayout.Label(KSPUtil.PrintDateDeltaCompact((int)(currentContract.Root.DateDeadline - Planetarium.fetch.time), true, true), CapComSkins.timerText);
					}
					else if (currentContract.Root.TimeDeadline != 0)
					{
						GUILayout.Label(lblMissionDuration, CapComSkins.headerText, GUILayout.ExpandWidth(false));
						GUILayout.Label(KSPUtil.PrintDateDeltaCompact((int)currentContract.Root.TimeDeadline, true, true),	CapComSkins.timerText);
					}
				GUILayout.EndHorizontal();
			}
            // Mission Duration
            else if (currentContract.Root.ContractState == Contract.State.Active)
			{
                GUILayout.BeginHorizontal();
                GUILayout.Label(lblMissionAccepted, CapComSkins.headerText, GUILayout.ExpandWidth(false));
                GUILayout.Label(KSPUtil.PrintDateCompact((int)currentContract.Root.DateAccepted, true, true), CapComSkins.timerText);
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
					if (currentContract.Root.DateDeadline != 0)
					{
						GUILayout.Label(lblMissionDeadline, CapComSkins.headerText, GUILayout.ExpandWidth(false));
						GUILayout.Label(KSPUtil.PrintDateDeltaCompact((int)(currentContract.Root.DateDeadline - Planetarium.fetch.time), true, true), CapComSkins.timerText);
					}
				GUILayout.EndHorizontal();
			}
            GUILayout.EndVertical();

            if (!string.IsNullOrEmpty(currentContract.Notes))
			{
                GUILayout.Label(lblMissionNotes, CapComSkins.headerText, GUILayout.Width(100));

                if (CapCom.Settings.hideNotes)
				{
					Rect r = GUILayoutUtility.GetLastRect();
					r.x += 100;
					r.y += 2;
					r.width = 16;
					r.height = 16;
					if (GUI.Button(r, currentContract.ShowNote ? CapComSkins.notesMinusIcon : CapComSkins.notesPlusIcon, CapComSkins.textureButton))
						currentContract.ShowNote = !currentContract.ShowNote;
				}

				if (!CapCom.Settings.hideNotes || currentContract.ShowNote)
					GUILayout.Label(currentContract.Notes, CapComSkins.noteText);
			}

			if (currentContract.ParameterCount > 0)
			{
                GUILayout.Label(lblObjectives, CapComSkins.headerText, GUILayout.Width(100));

                for (int i = 0; i < currentContract.ParameterCount; i++)
				{
					parameterContainer cp = currentContract.getParameter(i);
					if (cp == null)
						continue;
					if (cp.Level > 4)
						continue;

					if (string.IsNullOrEmpty(cp.Title))
						continue;

					drawParameter(cp);
				}
			}

            GUILayout.Label(lblRewards, CapComSkins.headerText, GUILayout.Width(80));

            sizedContent(currentContract.FundsAdvString, "", "", TransactionReasons.ContractAdvance);

			sizedContent(currentContract.FundsRewString, currentContract.SciRewString, currentContract.RepRewString, TransactionReasons.ContractReward);

			sizedContent(currentContract.FundsPenString, "", currentContract.RepPenString, TransactionReasons.ContractPenalty);

			if (currentContract.Root.ContractState == Contract.State.Offered && currentContract.DecPen > 0)
				sizedContent("", "", "- " + currentContract.DecPen.ToString("N0"), TransactionReasons.ContractDecline);

			GUILayout.EndScrollView();
		}

		private void drawIntervalNode(int i)
		{
			progressInterval interval = intervalNodes[i];

			if (interval == null)
				return;

			if (interval.Interval <= 1)
				return;

			GUILayout.Label(progressTitle(selectedProgress), CapComSkins.headerText, GUILayout.Width(200));

			for (int j = 1; j < interval.Interval; j++)
			{
				drawIntervalRecords(interval, j);
			}
		}

		private void drawStandardNodes()
		{
			GUILayout.Label(progressTitle(selectedProgress), CapComSkins.headerText, GUILayout.Width(200));

			for (int i = 0; i < standardNodes.Count; i++)
			{
				progressStandard standard = standardNodes[i];

				if (standard == null)
					continue;

				if (!standard.IsComplete)
					continue;

				drawStandardRecords(standard);
			}
		}

		private void drawPOINodes()
		{
			GUILayout.Label(progressTitle(selectedProgress), CapComSkins.headerText, GUILayout.Width(200));

			for (int i = 0; i < POInodes.Count; i++)
			{
				progressStandard POI = POInodes[i];

				if (POI == null)
					continue;

				if (!POI.IsComplete)
					continue;

				drawStandardRecords(POI, POI.BodyName);
			}
		}

		private void drawBodyNode(int i)
		{
			progressBodyCollection p = bodyNodes[i];

			if (p == null)
				return;

			if (!p.IsReached)
				return;

			GUILayout.Label(p.Body.displayName.LocalizeBodyName(), CapComSkins.headerText, GUILayout.Width(200));

			int l = bodySubNodes[i].Count;

			for (int j = 0; j < l; j++)
			{
				progressStandard BodyNode = bodySubNodes[i][j];

				if (BodyNode == null)
					continue;

				if (!BodyNode.IsComplete)
					continue;

				drawStandardRecords(BodyNode, BodyNode.Body.displayName.LocalizeBodyName());
			}
		}

		private void drawIntervalRecords(progressInterval p, int index)
		{
			GUILayout.Label(Localizer.Format(p.Descriptor, p.getRecord(index)), CapComSkins.parameterText);

			sizedContent(lblRewards, p.getScienceString(index), p.getRepString(index), TransactionReasons.ContractReward);
		}

		private void drawStandardRecords(progressStandard p, string s = "")
		{
			GUILayout.Label(Localizer.Format(p.Descriptor, s), CapComSkins.parameterText);

			if (!string.IsNullOrEmpty(p.Note))
			{
				GUILayout.Space(-7);
				GUILayout.Label(Localizer.Format(p.Note, p.NoteReference, p.KSPDateString), CapComSkins.noteText);
			}

			sizedContent(lblRewards, p.SciRewardString, p.RepRewardString, TransactionReasons.ContractReward);
		}

		private void drawParameter(parameterContainer cp)
		{
			bool notes = !string.IsNullOrEmpty(cp.Notes(true));

			GUILayout.BeginHorizontal();
			if (notes && CapCom.Settings.hideNotes)
				GUILayout.Space(30 + cp.Level * 8);
			else
				GUILayout.Space(16 + cp.Level * 8);

			GUILayout.BeginVertical();
			GUILayout.Label(cp.Title, cp.Level == 0 ? CapComSkins.parameterText : CapComSkins.subParameterText);
			Rect b = GUILayoutUtility.GetLastRect();

			if (notes && CapCom.Settings.hideNotes)
			{
				b.x -= 28;
				b.height = 16;
				b.width = 16;
				if (GUI.Button(b, cp.ShowNote ? CapComSkins.notesMinusIcon : CapComSkins.notesPlusIcon, CapComSkins.textureButton))
					cp.ShowNote = !cp.ShowNote;

				b.y += 4;
				b.x += 16;
				b.height = 10;
				b.width = 10;
				GUI.DrawTexture(b, parameterStateIcon(cp.CParam));
			}
			else
			{
				b.x -= 14;
				b.y += 4;
				b.height = 12;
				b.width = 12;
				GUI.DrawTexture(b, parameterStateIcon(cp.CParam));
			}

			if (notes)
			{
				if (!CapCom.Settings.hideNotes || cp.ShowNote)
					GUILayout.Label(cp.Notes(true), CapComSkins.noteText);
			}

			sizedContent(cp.FundsRewString, cp.SciRewString, cp.RepRewString, TransactionReasons.ContractReward);

			sizedContent(cp.FundsPenString, "", cp.RepPenString, TransactionReasons.ContractPenalty);
			GUILayout.EndVertical();
			GUILayout.EndHorizontal();

			int l = cp.ParameterCount;

			for (int j = 0; j < l; j++)
			{
				parameterContainer subP = cp.getParameter(j);

				if (subP == null)
					continue;
				if (subP.Level > 4)
					continue;

				if (string.IsNullOrEmpty(subP.Title))
					continue;

				drawParameter(subP);
			}
		}

		private void currentAgentInfo(int id)
		{
			if (currentContract == null)
				return;

			GUILayout.Space(10);

			infoScroll = GUILayout.BeginScrollView(infoScroll, GUILayout.Width(500));

            GUILayout.Label(lblAgencyDescription, CapComSkins.headerText);
            GUILayout.Label(currentContract.RootAgent.Description, CapComSkins.briefingText);

            if (currentContract.RootAgent.Mentality.Count > 0)
			{
				GUILayout.Label(lblAgencyMentality, CapComSkins.headerText);
				foreach (AgentMentality m in currentContract.RootAgent.Mentality)
				{
					if (string.IsNullOrEmpty(m.Description))
						continue;
                    GUILayout.Label(Localizer.Format(m.DisplayName), CapComSkins.synopsisText);
                    GUILayout.BeginHorizontal();
						GUILayout.Space(20);
						GUILayout.Label(m.Description, CapComSkins.briefingText);
					GUILayout.EndHorizontal();
				}
			}

			if (agentOfferedContracts.Count > 0)
			{
				GUILayout.Label(Localizer.Format("#CapCom_CurrentlyOffered"), CapComSkins.headerText);
				foreach (contractContainer c in agentOfferedContracts)
				{
					GUILayout.BeginHorizontal();
						GUILayout.Space(20);
						GUILayout.Label(c.Title, CapComSkins.agencyContractText);
					GUILayout.EndHorizontal();
				}
			}

			if (agentActiveContracts.Count > 0)
			{
				GUILayout.Label(Localizer.Format("#CapCom_CurrentlyActive"), CapComSkins.headerText);
				foreach (contractContainer c in agentActiveContracts)
				{
					GUILayout.BeginHorizontal();
						GUILayout.Space(20);
						GUILayout.Label(c.Title, CapComSkins.agencyContractText);
					GUILayout.EndHorizontal();
				}
			}

			GUILayout.EndScrollView();
		}

		private void rescaleHandle(int id)
		{
			Rect r = new Rect(WindowRect.width - 24, WindowRect.height - 24, 22, 22);
			GUI.DrawTexture(r, CapComSkins.resizeHandle);

			if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
			{
				if (r.Contains(Event.current.mousePosition))
				{
					resizing = true;
					dragStart = Input.mousePosition.y;
					dH = WindowRect.height;
					Event.current.Use();
				}
			}

			if (resizing)
			{
				if (Input.GetMouseButtonUp(0))
				{
					resizing = false;
					WindowRect.yMax = WindowRect.y + dH;
					CapCom.Settings.windowHeight = WindowRect.height;
					CapCom.Settings.Save();
				}
				else
				{
					float height = Input.mousePosition.y;
					if (Input.mousePosition.y < 0)
						height = 0;
					dH += dragStart - height;
					dragStart = height;
					WindowRect.yMax = WindowRect.y + dH;
					if (WindowRect.yMax > Screen.height)
					{
						WindowRect.yMax = Screen.height;
						dH = WindowRect.yMax - WindowRect.y;
					}
					if (dH < 300)
						dH = 300;
				}
			}
		}

		private void dropDown(int id)
		{
			if (dropdown)
			{
				if (sortMenu)
				{
					ddRect = new Rect(88, 68, 156, 100);
					GUI.Box(ddRect, "");
					Rect r = new Rect(ddRect.x + 5, ddRect.y + 5, 150, 20);
                    GUI.Label(r, lblSortOptions, CapComSkins.titleText);
                    for (int i = 1; i < 4; i++)
					{
						r.y += 22;
						if (GUI.Button(r, sortName(i), CapComSkins.menuButton))
						{
							CapCom.Settings.sortMode = i;
							CapCom.Settings.Save();
							sortContracts();
							sortMenu = false;
							dropdown = false;
						}
						Rect t = new Rect(r.x + 2, r.y + 2, 16, 16);
						GUI.DrawTexture(t, currencyIcon((Currency)(i - 1)));
					}
				}
				else if (warnCancel)
				{
					ddRect = new Rect(WindowRect.width - 230, 95, 160, 70);
					GUI.Box(ddRect, "");
					Rect r = new Rect(ddRect.x + 10, ddRect.y + 5, 140, 30);
					GUI.Label(r, lblCancelContract, CapComSkins.warningText);

                    float buttonWidth = 110;
                    float buttonHeight = 30;
                    float buttonX = ddRect.x + (ddRect.width - buttonWidth) / 2;
                    float buttonY = ddRect.y + 30;

                    r = new Rect(buttonX, buttonY, buttonWidth, buttonHeight);

                    if (GUI.Button(r, lblConfirm, CapComSkins.warningButton))
					{
						cancelContract();
						warnCancel = false;
						dropdown = false;
					}
				}
				else if (warnDecline)
				{
					ddRect = new Rect(WindowRect.width - 230, 95, 160, 70);
					GUI.Box(ddRect, "");
					Rect r = new Rect(ddRect.x + 10, ddRect.y + 5, 140, 30);
					GUI.Label(r, lblDeclineContract, CapComSkins.warningText);

                    float buttonWidth = 110;
                    float buttonHeight = 30;
                    float buttonX = ddRect.x + (ddRect.width - buttonWidth) / 2;
                    float buttonY = ddRect.y + 30;

                    r = new Rect(buttonX, buttonY, buttonWidth, buttonHeight);

                    if (GUI.Button(r, lblConfirm, CapComSkins.warningButton))
					{
						declineContract();
						warnDecline = false;
						dropdown = false;
					}
				}
				else
					dropdown = false;
			}
		}

		private void acceptContract()
		{
			int count = ContractSystem.Instance.GetActiveContractCount();
			maxContracts = getMaxContracts();

			if (CapComReflection.CCLoaded)
			{
				foreach (contractContainer cc in selectedContracts)
				{
					if (CapComReflection.canAccept(cc.Root))
					{
						if (!CapCom.Settings.activeLimit || count < maxContracts)
						{
							cc.Root.Accept();
							count++;
							if (cc.Root.GetType().Name == "ConfiguredContract")
							{
								if (contractParser.getOfferedContract(cc.Root.ContractGuid) == null)
								{
									offeredContracts.Remove(cc);
									cc.updateTimeValues();
									contractParser.addActiveContract(cc, true);
									contractParser.onContractStateChange.Fire(cc.Root);
								}
							}
						}
					}
				}
			}
			else
			{
				foreach (contractContainer cc in selectedContracts)
				{
					if (!CapCom.Settings.activeLimit || count < maxContracts)
					{
						cc.Root.Accept();
						count++;
					}
				}
			}

			if (selectedContracts.Count <= 1)
			{
				if (currentContract == null)
					selectContract(0);
				else if (contractIndex >= currentContracts.Count - 1)
					selectContract(0);
				else
					selectContract(contractIndex);
			}
			else
				selectContract(0);
		}

		private void cancelContract()
		{
			bool any = false;
			foreach (contractContainer cc in selectedContracts)
			{
				if (cc.Root.CanBeCancelled() || CapCom.Settings.forceCancel)
				{
					cc.Root.Cancel();
					any = true;
				}
			}

			if (!any)
				return;

			if (selectedContracts.Count <= 1)
			{
				if (currentContract == null)
					selectContract(0);
				else if (contractIndex >= currentContracts.Count - 1)
					selectContract(0);
				else
					selectContract(contractIndex);
			}
			else
				selectContract(0);
		}

		private void declineContract()
		{
			bool any = false;
			foreach (contractContainer cc in selectedContracts)
			{
				if (cc.Root.GetType().Name == "ConfiguredContract")
				{
					cc.Root.Decline();
					any = true;

					offeredContracts.Remove(cc);
					contractParser.removeOfferedContract(cc);
					contractParser.onContractStateChange.Fire(cc.Root);
				}
				else
				{
					if (cc.Root.CanBeDeclined() || CapCom.Settings.forceDecline)
					{
						cc.Root.Decline();
						any = true;
					}
				}
			}

			if (!any)
				return;

			if (selectedContracts.Count <= 1)
			{
				if (currentContract == null)
					selectContract(0);
				else if (contractIndex >= currentContracts.Count - 1)
					selectContract(0);
				else
					selectContract(contractIndex);
			}
			else
				selectContract(0);
		}

		private void selectContract(int i, bool selectMany = false)
		{
			contractIndex = i;

			if (!selectMany)
				selectedContracts.Clear();

			if (currentContracts.Count > 0)
				currentContract = currentContracts[contractIndex];
			else
				currentContract = null;

			if (selectMany && selectedContracts.Contains(currentContract))
				selectedContracts.Remove(currentContract);
			else
				selectedContracts.Add(currentContract);

			showAgency = false;
		}

		private void selectProgress(int i)
		{
			selectedProgress = i;
		}

		private void sizedContent(string funds, string sci, string rep, TransactionReasons type)
		{
			bool b1 = string.IsNullOrEmpty(funds);
			bool b2 = string.IsNullOrEmpty(sci);
			bool b3 = string.IsNullOrEmpty(rep);

			if (b1 && b2 && b3)
				return;

			Rect r = new Rect();

			rewardLabel(type, ref r);

			GUIStyle s;
			Vector2 sz = new Vector2();
			if (!b1)
			{
				r.width = 16;
				r.height = 16;
				GUI.DrawTexture(r, currencyIcon(Currency.Funds));
				s = currencyStyle(Currency.Funds);
				sz = s.CalcSize(new GUIContent(funds));

				r.x += 20;
				r.width = sz.x;
				r.height = sz.y;

				GUI.Label(r, funds, s);

				r.x += sz.x + 14;
			}

			if (!b2)
			{
				r.width = 16;
				r.height = 16;
				GUI.DrawTexture(r, currencyIcon(Currency.Science));
				s = currencyStyle(Currency.Science);
				sz = s.CalcSize(new GUIContent(sci));

				r.x += 20;
				r.width = sz.x;
				r.height = sz.y;

				GUI.Label(r, sci, s);

				r.x += sz.x + 14;
			}

			if (!b3)
			{
				r.width = 16;
				r.height = 16;
				GUI.DrawTexture(r, currencyIcon(Currency.Reputation));
				s = currencyStyle(Currency.Reputation);
				sz = s.CalcSize(new GUIContent(rep));

				r.x += 20;
				r.width = sz.x;
				r.height = sz.y;

				GUI.Label(r, rep, s);
			}
		}

        private void rewardLabel(TransactionReasons t, ref Rect r)
        {
            string labelText;
            GUIStyle labelStyle;

            switch (t)
            {
                case TransactionReasons.ContractAdvance:
                    labelText = lblAdvance;
                    labelStyle = CapComSkins.advance;
                    break;
                case TransactionReasons.ContractPenalty:
                    labelText = lblFailure;
                    labelStyle = CapComSkins.failure;
                    break;
                case TransactionReasons.ContractReward:
                    labelText = lblCompletion;
                    labelStyle = CapComSkins.completion;
                    break;
                case TransactionReasons.ContractDecline:
                    labelText = lblDecline;
                    labelStyle = CapComSkins.failure;
                    break;
                default:
                    return;
            }

            GUILayout.Label(labelText, labelStyle);

            Vector2 size = labelStyle.CalcSize(new GUIContent(labelText));
            r = GUILayoutUtility.GetLastRect();
            r.x += size.x;
        }

        private GUIStyle listStyle(int i)
		{
			return i == currentList ? CapComSkins.tabButton : CapComSkins.tabButtonInactive;
		}

		private GUIStyle currencyStyle(Currency t)
		{
			switch (t)
			{
				case Currency.Funds:
					return CapComSkins.funds;
				case Currency.Reputation:
					return CapComSkins.rep;
				default:
					return CapComSkins.sci;
			}
		}

		private Texture2D currencyIcon(Currency t)
		{
			switch (t)
			{
				case Currency.Funds:
					return CapComSkins.fundsGreen;
				case Currency.Reputation:
					return CapComSkins.repRed;
				default:
					return CapComSkins.science;
			}
		}

		private Texture2D contractPrestigeIcon(Contract.ContractPrestige p, bool vertical = true)
		{
			switch (p)
			{
				case Contract.ContractPrestige.Trivial:
					return vertical ? CapComSkins.goldStarVertical : CapComSkins.goldStar;
				case Contract.ContractPrestige.Significant:
					return vertical ? CapComSkins.goldStarTwoVertical : CapComSkins.goldStarTwo;
				default:
					return vertical ? CapComSkins.goldStarThreeVertical : CapComSkins.goldStarThree;
			}
		}

		private Texture2D parameterStateIcon(ContractParameter p)
		{
			switch (p.State)
			{
				case ParameterState.Complete:
					return CapComSkins.checkBox;
				case ParameterState.Incomplete:
					return CapComSkins.emptyBox;
				default:
					return CapComSkins.failBox;
			}
		}

		private string progressTitle(int i)
		{
			switch (i)
			{
                case 0:
					return Localizer.Format("#CapCom_Progress_AltitudeRecords");
                case 1:
					return Localizer.Format("#CapCom_Progress_SpeedRecords");
                case 2:
					return Localizer.Format("#CapCom_Progress_DistanceRecords");
                case 3:
					return Localizer.Format("#CapCom_Progress_DepthRecords");
                case 4:
					return Localizer.Format("#CapCom_Progress_StandardRecords");
                case 5:
					return Localizer.Format("#CapCom_Progress_POIRecords");
                default:
					progressBodyCollection p = bodyNodes[i - 6];

					if (p == null)
						return "";
                    string bodyName = p.Body.displayName.LocalizeBodyName();
					return string.Format(Localizer.Format("#CapCom_Progress_BodyRecords", bodyName));

            }
		}

		private string sortName(int i)
		{
			switch (i)
			{
				case 0:
					return Localizer.Format("#autoLOC_900332"); //Difficulty
                case 1:
					return Localizer.Format("#autoLOC_7001031"); //Funds
                case 2:
					return Localizer.Format("#autoLOC_7001032"); //Science
                case 3:
					return Localizer.Format("#autoLOC_7001033"); //Reputation
                case 4:
					return Localizer.Format("#CapCom_Agent"); //Agent
                case 5:
					return Localizer.Format("#autoLOC_7003308"); //Object
                case 6:
					return Localizer.Format("#autoLOC_8000081"); //Time
                default:
					return "";
			}
		}

	}
}
