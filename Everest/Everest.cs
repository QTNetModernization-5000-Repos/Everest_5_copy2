using System;

class Everest{

    public static bool Check(string str)
    {
        var fuji = Activator.CreateInstance(Type.GetType("AWS.Horizon.Fuji.FujiLibrary, AWS.Horizon.Fuji"));
        var matterhorn = Activator.CreateInstance(Type.GetType("AWS.Horizon.Matterhorn.MatterhornLibrary, AWS.Horizon.Matterhorn"));
        return (bool)fuji.GetType().GetMethod("Check").Invoke(fuji, new object[] { str }) ||
               (bool)matterhorn.GetType().GetMethod("Check").Invoke(matterhorn, new object[] { str }) ||
               str == "everest";
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}