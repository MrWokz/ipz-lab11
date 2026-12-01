using UnityEngine;

namespace Lab11
{
    public enum WeaponType { Sword, Bow, MagicOrb }

    /// <summary>Самостійна робота: загальний інтерфейс зброї з унікальною поведінкою кожного типу.</summary>
    public interface IWeapon
    {
        string Name { get; }
        int Damage { get; }
        float Range { get; }
        void Attack();
    }

    public class Sword : IWeapon
    {
        public string Name => "Меч";
        public int Damage => 25;
        public float Range => 1.5f;
        public void Attack() => Debug.Log($"{Name}: ближній удар! Шкода {Damage}, дальність {Range}");
    }

    public class Bow : IWeapon
    {
        public string Name => "Лук";
        public int Damage => 18;
        public float Range => 15f;
        public void Attack() => Debug.Log($"{Name}: постріл стрілою! Шкода {Damage}, дальність {Range}");
    }

    public class MagicOrb : IWeapon
    {
        public string Name => "Магічна куля";
        public int Damage => 40;
        public float Range => 8f;
        public void Attack() => Debug.Log($"{Name}: спалах вогню (ефект горіння)! Шкода {Damage}, дальність {Range}");
    }

    public static class WeaponFactory
    {
        public static IWeapon Create(WeaponType type)
        {
            switch (type)
            {
                case WeaponType.Sword: return new Sword();
                case WeaponType.Bow: return new Bow();
                case WeaponType.MagicOrb: return new MagicOrb();
                default: throw new System.ArgumentOutOfRangeException(nameof(type));
            }
        }
    }

    /// <summary>Вибір зброї через кнопки або клавіші 1/2/3.</summary>
    public class WeaponSelector : MonoBehaviour
    {
        private IWeapon current;

        void Start() => Equip(WeaponType.Sword);

        void Equip(WeaponType type)
        {
            current = WeaponFactory.Create(type);
            Debug.Log("Обрано зброю: " + current.Name);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) Equip(WeaponType.Sword);
            if (Input.GetKeyDown(KeyCode.Alpha2)) Equip(WeaponType.Bow);
            if (Input.GetKeyDown(KeyCode.Alpha3)) Equip(WeaponType.MagicOrb);
            if (Input.GetKeyDown(KeyCode.Space)) current.Attack();
        }

        void OnGUI()
        {
            GUI.Label(new Rect(Screen.width - 330, 10, 320, 25), "Зброя: " + current.Name + " (дальність " + current.Range + ")");
            if (GUI.Button(new Rect(Screen.width - 330, 40, 100, 28), "1 Меч")) Equip(WeaponType.Sword);
            if (GUI.Button(new Rect(Screen.width - 225, 40, 100, 28), "2 Лук")) Equip(WeaponType.Bow);
            if (GUI.Button(new Rect(Screen.width - 120, 40, 100, 28), "3 Куля")) Equip(WeaponType.MagicOrb);
            if (GUI.Button(new Rect(Screen.width - 330, 75, 310, 28), "Атакувати (Space)")) current.Attack();
        }
    }
}
