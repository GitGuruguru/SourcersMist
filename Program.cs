public class Entity 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Sprite { get; set; }
    // sprite exmpl 
    // tree
    //   ##$@ \n
    // #$(%@@$( \n 
    // #$(%&@^# \n
    //  $%*@)$ \n 
    //    ||  \n 
    //    ||  \n 
    public int Level { get; set; }
    public float Xp { get; set; }
    public int LevelCap { get; set; }
    public Entity(int id,string name, string sprite, int level , float xp, int levelcap)
    {
        Id = id;
        Name = name;
        Sprite = sprite;
        Level = level;
        Xp = xp;
        LevelCap = levelcap;
    }
}
// Human is a parent class for sourcer cursed one and zero 
public class Human : Entity
{
    public int HP {  get; set; }
    public int DMG { get; set; }
    public int DEF { get; set; }
    public int DEX { get; set; }
    public Human (int id, string name, string sprite, int level, float xp, int levelcap,int hp,  int dmg , int def , int dex) : base(id,name,sprite,level,xp,levelcap)
    {
        HP = hp;
        DMG = dmg;
        DEF = def;
        DEX = dex;
    }

}
public class Magicore
{
    public string Name { get; set; }
    public float Power { get; set; }
    public Magicore(string name, float power)
    {
        Name = name;
        Power = power;
    }
}
public class Sourcer : Human
{
    public float EctoEnergy { get; set; }
    public float EctoEnergyOutpt { get; set; }
    public float NegEctoEnergy { get; set; } = 0;
    public float NegEctoEnergyOutpt { get; set; } = 0;
    public Sourcer(int id, string name, string sprite, int level, float xp, int levelcap, int hp, int dmg, int def, int dex,float ectoEnergy, float ectoEnergyOutpt, float negEctoEnergy, float negEctoENergyOutpt) : base( id, name, sprite, level, xp, levelcap, hp, dmg,def,dex)
    {
        EctoEnergy = ectoEnergy;
        EctoEnergyOutpt = ectoEnergyOutpt;
        NegEctoEnergy = negEctoEnergy;
        NegEctoEnergyOutpt = negEctoENergyOutpt;
    }
}
public class CurseUser : Human
{
    public float EsoEnergy { get; set; }
    public float EsoEnergyOutpt { get; set; }
    public float NegEsoEnergy { get; set; } = 0;
    public float NegEsoEnergyOutpt { get; set; } = 0;
    public CurseUser(int id, string name, string sprite, int level, float xp, int levelcap, int hp, int dmg, int def, int dex, float esoEnergy, float esoEnergyOutpt, float negEctoEnergy, float negEctoENergyOutpt) : base(id, name, sprite, level, xp, levelcap, hp, dmg, def, dex)
    {
        EsoEnergy = esoEnergy;
        EsoEnergyOutpt = esoEnergyOutpt;
        NegEsoEnergy = negEctoEnergy;
        NegEsoEnergy = negEctoENergyOutpt;
    }
}
