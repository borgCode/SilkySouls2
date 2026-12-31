namespace SilkySouls2.Models
{
    public class EnemyAct(int id, bool isCombo)
    {
        public int Id { get; } = id;
        public string Name { get; } = isCombo ? $"{id} (combo)" : $"{id}";
    }
}
