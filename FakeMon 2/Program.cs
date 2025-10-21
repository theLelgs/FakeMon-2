
string key=null;
List<string> keyChoices = ["D1", "D2", "D3"];
List<string> starterChoices = ["a", "b", "c"];
while (keyChoices.Contains(key) == false)
{
    key = Console.ReadKey(true).Key.ToString();
}
string StarterChoice = starterChoices[keyChoices.IndexOf(key)];
List<double> statChangeMagnitude = [0.25 ,0.28 ,0.33 ,0.4 ,0.5 ,0.66 ,1 ,1.5 ,2 ,2.5 ,3 ,3.5 ,4];
List<Pokemon> EnemyTeam = [];
List<Pokemon> PlayerTeam = [];
// Move TestMove = new() {Name="TestMove", BasePower=20};
// Pokemon test = new() {HP=10, Name="Test", Moves = [TestMove], Level=10};


//Set up: 
// AddPokemonToTeam(test);
// CreateTeam("Player");
// CreateTeam("TestGuy");
// CreateTeam("Rival1"+StarterChoice);


//Actually run the game:

StartFight("Rival1" + StarterChoice);





//Fighting



//Methods: 

static List<string> getTeamStrings(string TrainerKey)
{
    StreamReader sr = new("TrainerList.txt");
    string line = sr.ReadLine();
    List<string> templist = [];
    while (line.Split(":")[0] != TrainerKey && line != null)
    {
        line = sr.ReadLine();
    }
    int splitlength = line.Split(":").Length;
    for (int a = 1; a < splitlength; a++)
    {
        templist.Add(line.Split(":")[a]);
    }
    sr.Close();
    return templist;
}
static Dictionary<string, int> getBaseStats(string Pokemon)
{
    Dictionary<string, int> tempDictionary = [];
    StreamReader sr = new("BaseStats.txt");
    string line = sr.ReadLine();
    // Console.WriteLine(line.Split("|")[0]);
    // Console.WriteLine(line);
    while (line.Split("|")[0] != Pokemon && line != null)
    {
        line = sr.ReadLine();
    }
    int splitlength = line.Split("|").Length;
    for(int a = 1; a<splitlength;a++)
    {
        tempDictionary.TryAdd(line.Split("|")[a].Split(":")[0], int.Parse(line.Split("|")[a].Split(":")[1]));
    }
    return tempDictionary;
}
static int CalculateStats(int BaseStat, int Level)
{
    return (BaseStat*2)*Level/100+5;
}
static List<Move> getMoveClass(List<string> moveNames)
{
    List<Move> tempList = [];
    foreach (string move in moveNames)
    {
        StreamReader sr = new("MoveStats.txt");
        string line = sr.ReadLine();
        while (line.Split("|")[0] != move && line != null)
        {
            line = sr.ReadLine();
        }
        Move tempMove = new() { Name=line.Split("|")[0],BasePower = int.Parse(line.Split("|")[1].Split(":")[1]), Accuracy = int.Parse(line.Split("|")[2].Split(":")[1]), PP = int.Parse(line.Split("|")[3].Split(":")[1]), Typing = line.Split("|")[4].Split(":")[1] };
        tempList.Add(tempMove);
    }
    return tempList;
}
double GetStatChange(string stat, Pokemon pokemon)
{
    return statChangeMagnitude[pokemon.StatChanges[stat]];
}
void UseAttack(Pokemon User, Pokemon Opponent, Move move)
{
    Pokemon Target = new();
    if (move.BasePower != 0)
    {
        int randomNum = Random.Shared.Next(101);
        if (randomNum <= move.Accuracy * User.Accuracy / Opponent.Evasion)
        {
            int DamageDealt = (((2 * User.Level / 5) + 2) * move.BasePower * User.Attack / Opponent.Defense / 50 + 2) * Random.Shared.Next(85, 101) / 100;
            Opponent.TempHP -= DamageDealt;
            Console.WriteLine($"{User.Name} dealt {DamageDealt} damage using {move.Name}");
        }
        else
        {
            Console.WriteLine($"{User.Name} missed their {move.Name} on {Opponent.Name}");
        }
    }
    else
    {
        StreamReader sr = new("MoveBonuses.txt");
        string line = sr.ReadLine();
        while (line.Split("|")[0] != move.Name && line != null)
        {
            line = sr.ReadLine();
        }
        if (line.Split("|")[1]=="Stat")
        {
            if (line.Split("|")[3] == "Self") Target = User; else Target = Opponent;
            int randomNum = Random.Shared.Next(101);
            // if (randomNum <= move.Accuracy * User.Accuracy / Target.Evasion)
            if (randomNum <= move.Accuracy)
            {
                if (Target.StatChanges[line.Split("|")[2].Split(":")[0]] + int.Parse(line.Split("|")[2].Split(":")[1]) < 0 == false && Target.StatChanges[line.Split("|")[2].Split(":")[0]] + int.Parse(line.Split("|")[2].Split(":")[1]) > statChangeMagnitude.Count - 1 == false)
                {
                    Target.StatChanges[line.Split("|")[2].Split(":")[0]] += int.Parse(line.Split("|")[2].Split(":")[1]);
                    UpdateStats(Target);
                    if (Target == User) Console.WriteLine($"{User.Name} changed their {line.Split("|")[2].Split(":")[0]} by {int.Parse(line.Split("|")[2].Split(":")[1])} stage(s)"); else Console.WriteLine($"The {User.Name} changed {Target.Name}'s {line.Split("|")[2].Split(":")[0]} by {int.Parse(line.Split("|")[2].Split(":")[1])} stage(s)");
                }
                
            }
            else
            {
                Console.WriteLine($"{User.Name} missed!");
                
            }
        }
    }
}
void CreateTeam(string TrainerName)
{
foreach (string PokemonInfoString in getTeamStrings(TrainerName))
{
    Pokemon TempPokemon = new() { Name = PokemonInfoString.Split("-")[0], Level = int.Parse(PokemonInfoString.Split("|")[0].Split("-")[1]), Moves = [] ,StatChanges=[]};
    Dictionary<string, int> basestats = getBaseStats(TempPokemon.Name);
        { //Sets stats based on pokemon level and base stats
            TempPokemon.HP = CalculateStats(basestats["HP"], TempPokemon.Level) + TempPokemon.Level + 5;
            TempPokemon.Attack = CalculateStats(basestats["Attack"], TempPokemon.Level);
            TempPokemon.Defense = CalculateStats(basestats["Defense"], TempPokemon.Level);
            TempPokemon.Speed = CalculateStats(basestats["Speed"], TempPokemon.Level);
            TempPokemon.Accuracy = basestats["Accuracy"];
            TempPokemon.Evasion = basestats["Evasion"];
        }
        foreach (string stat in basestats.Keys)
        {
            TempPokemon.StatChanges.Add(stat, statChangeMagnitude.IndexOf(1));
        }
    List<string> moveNames = [];
    for (int a = 1; a < PokemonInfoString.Split("|").Length; a++)
    {
        moveNames.Add(PokemonInfoString.Split("|")[a]);
    }
        TempPokemon.Moves = getMoveClass(moveNames);
        if (TrainerName != "Player")
        {
            EnemyTeam.Add(TempPokemon);
        }
        else
        {
            PlayerTeam.Add(TempPokemon);
        }
}
}
void WriteStats(Pokemon pokemon)
{
    Console.WriteLine($"Name: {pokemon.Name}");
    Console.WriteLine($"Level: {pokemon.Level}");
    Console.WriteLine($"HP: {pokemon.HP}");
    // Console.WriteLine($"Attack: {(int)(pokemon.Attack * GetStatChange("Attack", pokemon))}");
    Console.WriteLine($"Attack: {pokemon.Attack}");
    Console.WriteLine($"Defense: {pokemon.Defense}");
    Console.WriteLine($"Speed: {pokemon.Speed}");
    Console.WriteLine($"Accuracy: {pokemon.Accuracy}");
    Console.WriteLine($"Evasion: {pokemon.Evasion}");
}
void UpdateStats(Pokemon pokemon)
{
    pokemon.Attack = (int)(CalculateStats(getBaseStats(pokemon.Name)["Attack"], pokemon.Level) * GetStatChange("Attack", pokemon));
    pokemon.Defense = (int)(CalculateStats(getBaseStats(pokemon.Name)["Defense"], pokemon.Level) * GetStatChange("Defense", pokemon));
    pokemon.Speed = (int)(CalculateStats(getBaseStats(pokemon.Name)["Speed"], pokemon.Level) * GetStatChange("Speed", pokemon));
    pokemon.Accuracy = GetStatChange("Accuracy", pokemon);
    pokemon.Evasion = GetStatChange("Evasion", pokemon);
}
void StartFight(string Opponent)
{
    bool battling = true;
    CreateTeam("Player");
    Pokemon CurrentPlayerPokemon = PlayerTeam[0];
    HealTeam(PlayerTeam);
    CreateTeam(Opponent);
    Pokemon CurrentEnemyPokemon = EnemyTeam[0];
    HealTeam(EnemyTeam);
    
    while(battling)
    {
        bool DiedThisTurn = false;
        Console.WriteLine("New turn!\n");
        Console.WriteLine($"Player: {CurrentPlayerPokemon.Name}. HP={CurrentPlayerPokemon.TempHP}/{CurrentPlayerPokemon.HP}");
        Console.WriteLine($"Opponent: {CurrentEnemyPokemon.Name}. HP={CurrentEnemyPokemon.TempHP}/{CurrentEnemyPokemon.HP}");
        for (int a = 0; a < CurrentPlayerPokemon.Moves.Count; a++)
        {
            Console.WriteLine($"{a + 1}. {CurrentPlayerPokemon.Moves[a].Name}");
        }
        Console.Write("\n");
        string moveChoice = Console.ReadKey(true).KeyChar.ToString();
        int moveInt;
        while (!int.TryParse(moveChoice, out moveInt) || moveInt > CurrentPlayerPokemon.Moves.Count || moveInt == 0)
        {
            moveChoice = Console.ReadKey(true).KeyChar.ToString();
        }
        int randomChoice = Random.Shared.Next(2);
        if (CurrentPlayerPokemon.Speed > CurrentEnemyPokemon.Speed||CurrentPlayerPokemon.Speed==CurrentEnemyPokemon.Speed&&randomChoice==0)
        {
            UseAttack(CurrentPlayerPokemon, CurrentEnemyPokemon, CurrentPlayerPokemon.Moves[moveInt - 1]);
            if (CurrentEnemyPokemon.TempHP > 0)
            {
                // UseAttack(CurrentEnemyPokemon, CurrentPlayerPokemon, CurrentEnemyPokemon.Moves[Random.Shared.Next(CurrentEnemyPokemon.Moves.Count)]);
                UseAttack(CurrentEnemyPokemon, CurrentPlayerPokemon, ChooseEnemyMove(CurrentEnemyPokemon, CurrentPlayerPokemon));
            }
        }
        else if (CurrentEnemyPokemon.Speed > CurrentPlayerPokemon.Speed||CurrentPlayerPokemon.Speed==CurrentEnemyPokemon.Speed&&randomChoice==1)
        {
            // UseAttack(CurrentEnemyPokemon, CurrentPlayerPokemon, CurrentEnemyPokemon.Moves[Random.Shared.Next(CurrentEnemyPokemon.Moves.Count)]);
            UseAttack(CurrentEnemyPokemon, CurrentPlayerPokemon, ChooseEnemyMove(CurrentEnemyPokemon, CurrentPlayerPokemon));
            if (CurrentPlayerPokemon.TempHP > 0)
            {
                UseAttack(CurrentPlayerPokemon, CurrentEnemyPokemon, CurrentPlayerPokemon.Moves[moveInt - 1]);
            }
        }
        if (CurrentPlayerPokemon.TempHP <= 0) //Checks if players current pokemon is alive, allows player to switch to new pokemon if teammates exist
        {
            bool foundAlive = false;
            List<Pokemon> AliveList = [];
            foreach (Pokemon pokemon in PlayerTeam)
            {
                if (pokemon.TempHP > 0)
                {
                    foundAlive = true;
                    AliveList.Add(pokemon);
                }
            }
            if (foundAlive == false)
            {
                battling = false;
            }
            else
            {
                Console.WriteLine("\nWho do you send out?");
                for (int a = 0; a < AliveList.Count; a++)
                {
                    Console.WriteLine($"{a + 1}. {AliveList[a].Name}, HP = {AliveList[a].TempHP}/{AliveList[a].HP}");
                }
                int inputInt;
                string input = Console.ReadKey(true).KeyChar.ToString();
                Console.WriteLine("TEST");
                // while (!int.TryParse(input, out int inputint) && inputint > PlayerTeam.Count && inputint < 0 && PlayerTeam[inputint].TempHP <= 0)
                while (!int.TryParse(input, out inputInt) || input == "0" || inputInt > AliveList.Count)
                {
                    input = Console.ReadKey(true).KeyChar.ToString();
                    Console.WriteLine("TEST");
                }
                CurrentPlayerPokemon = AliveList[inputInt - 1];
                DiedThisTurn = true;
            }
        }
        if (CurrentEnemyPokemon.TempHP <= 0)//Checks if opponents pokemon have died, replaces them with random teamate if able 
        {
            bool foundAlive = false;
            List<Pokemon> aliveList = [];
            foreach (Pokemon pokemon in EnemyTeam)
            {
                if (pokemon.TempHP > 0)
                {
                    foundAlive = true;
                    aliveList.Add(pokemon);
                }
            }
            if (foundAlive == false)
            {
                battling = false;
            }
            else
            {
                CurrentEnemyPokemon = aliveList[Random.Shared.Next(aliveList.Count)];
                Console.WriteLine($"New enemy is {CurrentEnemyPokemon.Name}");
            }
        }
        if (!DiedThisTurn)
        {
            Console.ReadKey(true);
        }
        Console.Clear();
    }
}
void HealTeam(List<Pokemon> team)
{
    foreach (Pokemon pokemon in team)
    {
        pokemon.TempHP = pokemon.HP;
    }
}
Move ChooseEnemyMove(Pokemon User, Pokemon Opponent)
{
    List<Move> moves = User.Moves;
    List<Move> movesToUse = [];
    foreach (Move move in moves)
    {
        StreamReader sr = new("MoveStats.txt");
        string MoveStatString = sr.ReadLine();
        while (MoveStatString.Split("|")[0] != move.Name && MoveStatString != null)
        {
            MoveStatString = sr.ReadLine();
        }
        if (MoveStatString.Split("|")[1].Split(":")[1] == "0")
        {
            StreamReader sr2 = new("MoveBonuses.txt");
            string line = sr2.ReadLine();
            while (line.Split("|")[0] != move.Name && line != null)
            {
                line = sr2.ReadLine();
            }
            Pokemon Target;
            if (line.Split("|")[3] == "Opponent") Target = Opponent; else Target = User;
            if (Target.StatChanges[line.Split("|")[2].Split(":")[0]] + int.Parse(line.Split("|")[2].Split(":")[1]) < 0 == false && Target.StatChanges[line.Split("|")[2].Split(":")[0]] + int.Parse(line.Split("|")[2].Split(":")[1]) > statChangeMagnitude.Count - 1 == false)
            {
                movesToUse.Add(move);
            }
        }
        else
        {
            movesToUse.Add(move);
        }  
    }
    return movesToUse[Random.Shared.Next(movesToUse.Count)];
}
// void AddPokemonToTeam(Pokemon pokemon)
// {
//     StreamReader sr3 = new("writingtest.txt");
//     string line = sr3.ReadLine();
//     Console.WriteLine(line);
//     Console.ReadKey();
//     sr3.Close();
//     StreamWriter wr = new("writingtest.txt");
//     string toWrite = $"{line}:{pokemon.Name}-{pokemon.Level}|";
//     foreach (Move move in pokemon.Moves)
//     {
//         toWrite += move.Name + "|";
//     }
//     Console.WriteLine(toWrite);
//     wr.WriteAsync(toWrite);
// }



//Classes: 
class Pokemon
{
    public string Name;
    public int Level;
    public int HP;
    public int TempHP;
    public int Defense;
    public int Attack;
    public int Speed;
    public double Accuracy;
    public double Evasion;
    public List<Move> Moves;
    public Dictionary<string, int> StatChanges;
}
class Move
{
    public string Name;
    public int BasePower;
    public int PP;
    public int Accuracy;
    public string Typing;
}


