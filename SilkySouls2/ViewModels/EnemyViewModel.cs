using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SilkySouls2.enums;
using SilkySouls2.GameIds;
using SilkySouls2.Interfaces;
using SilkySouls2.Memory;
using SilkySouls2.Models;
using SilkySouls2.Services;
using SilkySouls2.Utilities;

namespace SilkySouls2.ViewModels
{
    public class EnemyViewModel : BaseViewModel
    {
        private readonly IEnemyService _enemyService;
        private readonly HotkeyManager _hotkeyManager;
        private readonly IEzStateService _ezStateService;
        private readonly IEventService _eventService;

        public EnemyViewModel(IEnemyService enemyService, HotkeyManager hotkeyManager, IEzStateService ezStateService,
            StateService stateService, IEventService eventService)
        {
            _enemyService = enemyService;
            _hotkeyManager = hotkeyManager;
            _ezStateService = ezStateService;
            _eventService = eventService;


            stateService.Subscribe(State.Loaded, OnGameLoaded);
            stateService.Subscribe(State.NotLoaded, OnGameNotLoaded);
            stateService.Subscribe(State.FirstLoaded, OnGameFirstLoaded);
            stateService.Subscribe(State.AreaChanged, OnAreaChanged);

            RegisterHotkeys();

            _availableForlornAreas = new ObservableCollection<ForlornArea>(ForlornArea.All);

            if (_availableForlornAreas.Count > 0)
            {
                SelectedForlornArea = _availableForlornAreas[0];
            }
        }

        private void RegisterHotkeys()
        {
            _hotkeyManager.RegisterAction(HotkeyActions.DisableAi, () => { IsAllDisableAiEnabled = !IsAllDisableAiEnabled; });
        }

        private bool _areOptionsEnabled;

        public bool AreOptionsEnabled
        {
            get => _areOptionsEnabled;
            set => SetProperty(ref _areOptionsEnabled, value);
        }

        private bool _isAllDisableAiEnabled;

        public bool IsAllDisableAiEnabled
        {
            get => _isAllDisableAiEnabled;
            set
            {
                if (SetProperty(ref _isAllDisableAiEnabled, value))
                {
                    _enemyService.ToggleDisableAi(_isAllDisableAiEnabled);
                }
            }
        }

        private bool _isPigSummonsEnabled;

        public bool IsPigSummonsEnabled
        {
            get => _isPigSummonsEnabled;
            set
            {
                if (SetProperty(ref _isPigSummonsEnabled, value))
                {
                    if (_isPigSummonsEnabled)
                    {
                        IsSkellySummonsEnabled = false;
                        IsVelstadtSummonEnabled = false;
                        _enemyService.ToggleElanaSummons(_isPigSummonsEnabled);
                    }
                    else
                    {
                        _enemyService.ToggleElanaSummons(_isPigSummonsEnabled);
                    }
                }
            }
        }

        private bool _isSkellySummonsEnabled;

        public bool IsSkellySummonsEnabled
        {
            get => _isSkellySummonsEnabled;
            set
            {
                if (SetProperty(ref _isSkellySummonsEnabled, value))
                {
                    if (_isSkellySummonsEnabled)
                    {
                        IsPigSummonsEnabled = false;
                        IsVelstadtSummonEnabled = false;
                        _enemyService.ToggleElanaSummons(_isSkellySummonsEnabled, 0x5);
                    }
                    else
                    {
                        _enemyService.ToggleElanaSummons(_isSkellySummonsEnabled);
                    }
                }
            }
        }

        private bool _isVelstadtSummonEnabled;

        public bool IsVelstadtSummonEnabled
        {
            get => _isVelstadtSummonEnabled;
            set
            {
                if (SetProperty(ref _isVelstadtSummonEnabled, value))
                {
                    if (_isVelstadtSummonEnabled)
                    {
                        IsPigSummonsEnabled = false;
                        IsSkellySummonsEnabled = false;
                        _enemyService.ToggleElanaSummons(_isVelstadtSummonEnabled, 0x62);
                    }
                    else
                    {
                        _enemyService.ToggleElanaSummons(_isVelstadtSummonEnabled);
                    }
                }
            }
        }
        private bool _isNoFrejaSpidersEnabled;

        public bool IsNoFrejaSpidersEnabled
        {
            get => _isNoFrejaSpidersEnabled;
            set
            {
                if (SetProperty(ref _isNoFrejaSpidersEnabled, value) && AreOptionsEnabled)
                {
                    _enemyService.ToggleNoFrejaSpiders(_isNoFrejaSpidersEnabled);
                }
            }
        }

        private bool _isMadWarriorSpawnEnabled;
        public bool IsMadWarriorSpawnEnabled
        {
            get => _isMadWarriorSpawnEnabled;
            set
            {
                if (!SetProperty(ref _isMadWarriorSpawnEnabled, value)) return;
                if (_isMadWarriorSpawnEnabled)
                {
                    UpdateMadWarriorStatus();
                }
                else
                {
                    MadWarriorStatusText = "";
                }
                
            }
        }
        private string _madWarriorStatusText;
        public string MadWarriorStatusText
        {
            get => _madWarriorStatusText;
            set => SetProperty(ref _madWarriorStatusText, value);
        }
        private Brush _madWarriorStatusColor;
        public Brush MadWarriorStatusColor
        {
            get => _madWarriorStatusColor;
            set => SetProperty(ref _madWarriorStatusColor, value);
        }
        
        private void UpdateMadWarriorStatus()
        {
            if (!AreOptionsEnabled) return;
            if (_eventService.GetEvent(EventFlag.MadWarriorSpawn))
            {
                MadWarriorStatusText = "Spawned";
                MadWarriorStatusColor = Brushes.Chartreuse;
            }
            else
            {
                MadWarriorStatusText = "Not Spawned";
                MadWarriorStatusColor = Brushes.Red;
            }
        }


        private ObservableCollection<ForlornArea> _availableForlornAreas;

        public ObservableCollection<ForlornArea> AvailableForlornAreas
        {
            get => _availableForlornAreas;
            private set => SetProperty(ref _availableForlornAreas, value);
        }

        private ForlornArea _selectedForlornArea;

        public ForlornArea SelectedForlornArea
        {
            get => _selectedForlornArea;
            set
            {
                if (!SetProperty(ref _selectedForlornArea, value)) return;
                CurrentAreaName = value?.AreaName ?? "No Forlorn selected";
                IsForlornAvailable = value != null;
                OnPropertyChanged(nameof(ForlornIndexes));

                Application.Current.Dispatcher.BeginInvoke(new Action(() => { SelectedForlornIndex = 0; }));
            }
        }

        private bool _isScholar;

        public bool IsScholar
        {
            get => _isScholar;
            private set => SetProperty(ref _isScholar, value);
        }


        private bool _isForlornAvailable;

        public bool IsForlornAvailable
        {
            get => _isForlornAvailable;
            private set => SetProperty(ref _isForlornAvailable, value);
        }


        private string _currentAreaName = "No Forlorn in this area";

        public string CurrentAreaName
        {
            get => _currentAreaName;
            private set => SetProperty(ref _currentAreaName, value);
        }

        private int _selectedForlornIndex;

        public int SelectedForlornIndex
        {
            get => _selectedForlornIndex;
            set
            {
                if (!SetProperty(ref _selectedForlornIndex, value)) return;
                if (SelectedForlornArea == null || !IsGuaranteedSpawnEnabled) return;
                _enemyService.UpdateForlornIndex(_selectedForlornIndex + 1);
                _enemyService.ToggleForlornSpawn(true,
                    SelectedForlornArea.FunctionId,
                    _selectedForlornIndex + 1);
            }
        }

        private bool _isGuaranteedSpawnEnabled;

        public bool IsGuaranteedSpawnEnabled
        {
            get => _isGuaranteedSpawnEnabled;
            set
            {
                if (!SetProperty(ref _isGuaranteedSpawnEnabled, value)) return;
                if (SelectedForlornArea != null)
                {
                    _enemyService.ToggleForlornSpawn(_isGuaranteedSpawnEnabled,
                        SelectedForlornArea.FunctionId,
                        SelectedForlornIndex + 1);
                }
            }
        }

        public IEnumerable<string> ForlornIndexes
        {
            get
            {
                if (SelectedForlornArea?.Spawns == null)
                    return Enumerable.Empty<string>();
                return SelectedForlornArea.Spawns
                    .Select((spawn, i) => $"{i + 1}: {spawn.LocationName}")
                    .ToArray();
            }
        }

        public void SpawnForlorn()
        {
            var overrideCommand = SelectedForlornArea.Spawns[SelectedForlornIndex].OverridePositionCommand;
            var areaId = SelectedForlornArea.AreaId;
            var areaIndex = SelectedForlornArea.AreaIndex;

            var generateCommand = SelectedForlornArea.Spawns[SelectedForlornIndex].GenerateNpcCommand;

            Task.Run(() =>
            {
                _ezStateService.ExecuteEventFromGameThread(overrideCommand, areaId, areaIndex);
                _ezStateService.ExecuteEventFromGameThread(generateCommand, areaId, areaIndex);
            });
        }


        private void OnGameFirstLoaded()
        {
            if (IsAllDisableAiEnabled) _enemyService.ToggleDisableAi(true);
            IsScholar = PatchManager.Current.Edition == GameEdition.Scholar;
        }

        private void OnGameLoaded()
        {
            AreOptionsEnabled = true;
            if (IsPigSummonsEnabled) _enemyService.ToggleElanaSummons(IsPigSummonsEnabled);
            if (IsSkellySummonsEnabled) _enemyService.ToggleElanaSummons(_isSkellySummonsEnabled, 0x5);
            if (IsVelstadtSummonEnabled) _enemyService.ToggleElanaSummons(_isVelstadtSummonEnabled, 0x62);
            if (IsNoFrejaSpidersEnabled) _enemyService.ToggleNoFrejaSpiders(true);
            if (IsMadWarriorSpawnEnabled) UpdateMadWarriorStatus();
        }
        
        private void OnAreaChanged(object[] args)
        {
            if (!AreOptionsEnabled || !IsNoFrejaSpidersEnabled) return;
            if ((int)args[0] == Area.BrightstoneCove.MapId) _enemyService.ToggleNoFrejaSpiders(true);
        }

        private void OnGameNotLoaded()
        {
            AreOptionsEnabled = false;
        }
    }
}