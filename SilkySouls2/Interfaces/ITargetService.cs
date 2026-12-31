//

using System.Collections.Generic;
using System.Numerics;
using SilkySouls2.Models;
using SilkySouls2.Models.Target;

namespace SilkySouls2.Interfaces
{
    public interface ITargetService
    {
        void ToggleTargetHook(bool isEnabled);
        int GetTargetHp();
        int GetTargetMaxHp();
        void SetTargetHp(int health);
        nint GetTargetChrCtrl();
        Vector3 GetTargetPos();
        (bool PoisonToxic, bool Bleed) GetImmunities();
        void ToggleCurrentActHook(bool isEnabled);
        void ToggleForceAttack(bool isEnabled);
        void SetForcedAct(int act);
        List<EnemyAct> GetEnemyActs();
        void SetTargetSpeed(float value);
        float GetTargetSpeed();
        void ClearLockedTarget();
        void ToggleTargetAi(bool isDisableTargetAiEnabled);
        bool IsAiDisabled(nint targetChrCtrl);
        void ClearDisableEntities();
        bool IsLightPoiseImmune();
        int GetChrParam(int chrParamOffset);
        float GetChrCommonParam(int chrCommonOffset);
        TargetState GetTargetState();
        TargetMaxValues GetMaxValues();
        void ToggleDistHook(bool isEnabled);
        float GetDist();
        void KillAllExceptTarget();
        string GetCurrentAttack();
    }
}
