
using Collada141;
using System.IO;
using TpacTool.IO;
using TpacTool.IO.Assimp;
using TpacTool.Lib;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Hello, World!");

        var pkg = new AssetPackage(@"C:\downloads\tpac\pack0.tpac");

        var meta = pkg.Items.OfType<Metamesh>().FirstOrDefault();

        var path = @"C:\downloads\outp.dae";

        if (AssimpModelExporter.IsAssimpAvailable())
        {
            AssimpModelExporter.ExportToFile(path, meta, null, ModelExporter.ModelExportOption.ExportAllLod | ModelExporter.ModelExportOption.YAxisUp | ModelExporter.ModelExportOption.FixBoneForBlender);
        }
        else
        {
            //ModelExporter.ExportToFile(path, Asset, skeleton, option);
        }

        var dbg = 2;
    }
}

