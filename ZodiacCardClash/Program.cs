using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ZodiacCardClash
{
    public enum CardType { FIRE, WATER, WOOD, METAL, EARTH }
    public enum StatusEffect { None, Burned, Drenched, Rooted, Poisoned }

    public abstract class CardBase
    {
        private string _animal;
        private CardType _type;
        private int _hp;
        private int _attack;
        private int _rarity;
        private string _material;
        private string _attackCode;

        public string Animal { get => _animal; set => _animal = value; }
        public CardType Type { get => _type; set => _type = value; }
        public int HP { get => _hp; set => _hp = value; }
        public int Attack { get => _attack; set => _attack = value; }
        public int Rarity { get => _rarity; set => _rarity = value; }
        public string Material { get => _material; set => _material = value; }
        public string AttackCode { get => _attackCode; set => _attackCode = value; }

        public abstract void PrintCard(bool isBattleView, int index = -1);
    }

    public class Card : CardBase
    {
        public bool IsMythical { get; set; }
        public string MythicalName { get; set; }
        public string SpecialMove { get; set; }

        public Card(string animal, CardType type, int hp, int attack, int rarity, string material, bool isMythical, string atkCode, string mythicalName = "", string specialMove = "None")
        {
            Animal = animal; Type = type; HP = hp; Attack = attack;
            Rarity = rarity; Material = material; IsMythical = isMythical;
            AttackCode = atkCode; MythicalName = mythicalName; SpecialMove = specialMove;
        }

        public override void PrintCard(bool isBattleView, int index = -1)
        {
            if (!isBattleView)
            {
                string numberPrefix = index != -1 ? $"#{index + 1} ".PadRight(5) : "";
                string rarityLabel = IsMythical ? "LEGEND" : Rarity.ToString();
                string identity = IsMythical ? $"[LEGEND] {MythicalName} ({Animal})" : $"{Material} {Animal}";
                Console.WriteLine($"{numberPrefix}| {identity.PadRight(30)} | Type: {Type.ToString().PadRight(6)} | ATK: {Attack} | HP: {HP} | Rarity: {rarityLabel} |");
                return;
            }

            string top, mid, bot;
            if (IsMythical) { top = ">>>"; bot = "<<<"; mid = "]  ["; }
            else
            {
                switch (Rarity)
                {
                    case 1: top = bot = "+--+"; mid = "|  |"; break;
                    case 2: top = bot = "+==+"; mid = "|  |"; break;
                    case 3: top = bot = "****"; mid = "* *"; break;
                    case 4: top = bot = "@@@@"; mid = "@  @"; break;
                    case 5: top = bot = "####"; mid = "#  #"; break;
                    case 6: top = bot = "#===#"; mid = "[  ]"; break;
                    default: top = bot = "+--+"; mid = "|  |"; break;
                }
            }

            string displayName = IsMythical ? MythicalName : $"{Material} {Animal}";
            int frameWidth = (Rarity == 6 || IsMythical) ? 42 : 40;

            Console.WriteLine(top.PadRight(frameWidth, top[top.Length - 1]));
            Console.WriteLine($"{mid[0]} NAME: {displayName.ToUpper().PadRight(30)} {mid[mid.Length - 1]}");
            Console.WriteLine($"{mid[0]} ELEMENT: {Type.ToString().PadRight(27)} {mid[mid.Length - 1]}");
            Console.WriteLine($"{mid[0]} ATTACK: {Attack.ToString().PadRight(28)} {mid[mid.Length - 1]}");

            if (IsMythical)
                Console.WriteLine($"{mid[0]} SPECIAL: {SpecialMove.PadRight(27)} {mid[mid.Length - 1]}");

            Console.WriteLine($"{mid[0]} HP: {HP.ToString().PadRight(32)} {mid[mid.Length - 1]}");
            Console.WriteLine(bot.PadRight(frameWidth, bot[bot.Length - 1]));
        }
    }

    public class Game
    {
        private List<Card> _deck = new List<Card>();
        private List<Card> _binder = new List<Card>();
        private Random _rng = new Random();

        private static readonly Dictionary<CardType, (string name, StatusEffect effect)> Spells = new()
        {
            { CardType.FIRE, ("Burn Down", StatusEffect.Burned) },
            { CardType.WATER, ("Hydro Blast", StatusEffect.Drenched) },
            { CardType.WOOD, ("Root Frenzy", StatusEffect.Rooted) },
            { CardType.EARTH, ("Tremor", StatusEffect.None) },
            { CardType.METAL, ("Mercury Venom", StatusEffect.Poisoned) }
        };

        public void Start()
        {
            LoadMasterDeck("cards.txt");
            LoadSavedProgress();
            MainMenu();
        }

        private void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ZODIAC CARD CLASH ===");
                Console.WriteLine($"[Main Deck: {_deck.Count} | Binder: {_binder.Count}]");
                Console.WriteLine("1. Pull 5 Cards\n2. Open Binder\n3. CLASH\n4. Card Dictionary\n5. Save and Exit");
                string choice = Console.ReadLine();
                if (choice == "1") Pull();
                else if (choice == "2") BinderMenu();
                else if (choice == "3") Battle();
                else if (choice == "4") ShowDictionary();
                else { SaveProgress(); break; }
            }
        }

        private void BinderMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== YOUR BINDER ===");
                Console.WriteLine("1. View All Cards");
                Console.WriteLine("2. Clear Binder (Delete Progress)");
                Console.WriteLine("3. Back to Main Menu");
                string choice = Console.ReadLine();
                if (choice == "1") ShowList(_binder, "COLLECTION");
                else if (choice == "2") ClearBinderLogic();
                else if (choice == "3") break;
            }
        }

        private void ClearBinderLogic()
        {
            Console.Write("\nWARNING: This will delete all your cards. Proceed? (Y/N): ");
            if (Console.ReadLine().ToUpper() == "Y")
            {
                _binder.Clear();
                if (File.Exists("binder.txt")) File.Delete("binder.txt");
                Console.WriteLine("Binder has been cleared.");
                Console.ReadKey();
            }
        }

        private void ShowDictionary()
        {
            ShowList(_deck, "MASTER DICTIONARY (ALL CARDS)");
        }

        private void ShowList(List<Card> list, string title)
        {
            Console.Clear();
            Console.WriteLine($"--- {title} ---");
            if (list.Count == 0) Console.WriteLine("[Empty]");
            for (int i = 0; i < list.Count; i++)
            {
                list[i].PrintCard(false, i);
            }
            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }

        private void LoadMasterDeck(string path)
        {
            if (File.Exists(path))
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    try
                    {
                        var d = line.Split(',');
                        if (d.Length < 7) continue;

                        string atkCode = d.Length > 7 ? d[7] : "GEN-01";
                        string mythName = d.Length > 8 ? d[8] : "";
                        string specMove = d.Length > 9 ? d[9] : "None";

                        _deck.Add(new Card(d[0], (CardType)Enum.Parse(typeof(CardType), d[1]),
                            int.Parse(d[2]), int.Parse(d[3]), int.Parse(d[4]), d[5],
                            bool.Parse(d[6]), atkCode, mythName, specMove));
                    }
                    catch { }
                }
            }
            if (_deck.Count == 0) GenerateFallbackCards();
        }

        private void GenerateFallbackCards()
        {
            _deck.Add(new Card("Rat", CardType.FIRE, 150, 70, 1, "Yuansu", false, "F01"));
            _deck.Add(new Card("Dragon", CardType.WATER, 200, 85, 6, "Jade", true, "W01", "Ao Guang", "Tsunami"));
            _deck.Add(new Card("Monkey", CardType.WOOD, 160, 80, 6, "Jade", true, "WD01", "Sun Wukong", "72 Transforms"));
        }

        private void SaveProgress()
        {
            var lines = _binder.Select(c => $"{c.Animal},{c.Type},{c.HP},{c.Attack},{c.Rarity},{c.Material},{c.IsMythical},{c.AttackCode},{c.MythicalName},{c.SpecialMove}");
            File.WriteAllLines("binder.txt", lines);
        }

        private void LoadSavedProgress()
        {
            if (!File.Exists("binder.txt")) return;
            foreach (var line in File.ReadAllLines("binder.txt"))
            {
                try
                {
                    var d = line.Split(',');
                    if (d.Length < 7) continue;

                    string atkCode = d.Length > 7 ? d[7] : "GEN-01";
                    string mythName = d.Length > 8 ? d[8] : "";
                    string specMove = d.Length > 9 ? d[9] : "None";

                    _binder.Add(new Card(d[0], (CardType)Enum.Parse(typeof(CardType), d[1]),
                        int.Parse(d[2]), int.Parse(d[3]), int.Parse(d[4]), d[5],
                        bool.Parse(d[6]), atkCode, mythName, specMove));
                }
                catch { }
            }
        }

        private void Pull()
        {
            if (_deck.Count < 5) return;
            var pulls = _deck.OrderBy(x => _rng.Next()).Take(5).ToList();
            _binder.AddRange(pulls);
            SaveProgress();
            Console.Clear();
            Console.WriteLine("--- PULLED 5 CARDS ---");
            foreach (var c in pulls) c.PrintCard(true);
            Console.ReadKey();
        }

        private void Battle()
        {
            if (_binder.Count < 5) { Console.WriteLine("Need 5 cards to CLASH!"); Console.ReadKey(); return; }

            int pHP = 200, oppHP = 200;
            var pHand = _binder.OrderBy(x => _rng.Next()).Take(5).ToList();
            var oppHand = _deck.OrderBy(x => _rng.Next()).Take(5).ToList();

            while (pHP > 0 && oppHP > 0)
            {
                Console.Clear();
                Console.WriteLine($"PLAYER: {pHP} HP | OPPONENT: {oppHP} HP\n");
                Console.WriteLine("YOUR HAND:");
                for (int i = 0; i < pHand.Count; i++) { Console.Write($"[{i + 1}] "); pHand[i].PrintCard(false); }
                Console.WriteLine("\n[S] Surrender");

                string input = Console.ReadLine().ToUpper();
                if (input == "S") return;

                if (int.TryParse(input, out int choice) && choice > 0 && choice <= pHand.Count)
                {
                    Card pCard = pHand[choice - 1];
                    Card oppCard = oppHand[_rng.Next(oppHand.Count)];

                    Console.Clear();
                    Console.WriteLine("--- CLASH REVEAL ---");
                    pCard.PrintCard(true);
                    Console.WriteLine("      VS");
                    oppCard.PrintCard(true);

                    ExecuteTurns(pCard, oppCard, ref pHP, ref oppHP);

                    pHand.RemoveAt(choice - 1);
                    pHand.Add(_binder[_rng.Next(_binder.Count)]);
                }
                Console.WriteLine("\nPress any key for the next turn...");
                Console.ReadKey();
            }
            Console.WriteLine(pHP > 0 ? "\n*** VICTORY! ***" : "\n*** DEFEAT! ***");
            Console.ReadKey();
        }

        private void ExecuteTurns(Card p, Card o, ref int pHP, ref int oHP)
        {
            bool pAdv = (p.Type == CardType.FIRE && o.Type == CardType.METAL) ||
                        (p.Type == CardType.METAL && o.Type == CardType.WOOD) ||
                        (p.Type == CardType.WOOD && o.Type == CardType.EARTH) ||
                        (p.Type == CardType.EARTH && o.Type == CardType.WATER) ||
                        (p.Type == CardType.WATER && o.Type == CardType.FIRE);

            Console.WriteLine($"\n[ATK CODE: {p.AttackCode}] Move Used: {Spells[p.Type].name}");

            int pDmg = pAdv ? p.Attack + 20 : p.Attack;
            oHP -= pDmg;
            Console.WriteLine($"Turn 1: User deals {pDmg} damage to Opponent.");

            pHP -= o.Attack;
            Console.WriteLine($"Turn 2: Opponent deals {o.Attack} damage to User.");

            if (p.IsMythical)
            {
                Console.WriteLine($"\n>>> {p.MythicalName} activates {p.SpecialMove}! <<<");
                Console.WriteLine("Press any key to flip the coin...");
                Console.ReadKey(true);
                if (_rng.Next(2) == 0) { oHP -= 20; Console.WriteLine("HEADS! Dealt 20 bonus damage."); }
                else Console.WriteLine("TAILS... Special move failed.");
            }
        }
    }

    class Program { static void Main() => new Game().Start(); }
}