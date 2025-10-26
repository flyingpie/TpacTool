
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
        //var pkg = new AssetPackage(@"C:\downloads\Eagle Rising - BL 1.2.9 - RBM Combat Required-2428-3-2-6-1707630333\CA_EagleRising\AssetPackages\pack0.tpac");

        var dir = "C:/Downloads/export";

        var i = 0;

        foreach (var item in pkg.Items)
        {
            var path = Path.Combine(dir, item.Name);

            if (item is Texture tex)
            {
                //                var path = $@"C:\downloads\outp_{i++}";

                path += ".png";

                TextureExporter.ExportToFile<PngExporter>(path, tex);

                var xx = 2;
            }

            if (item is Metamesh meta)
            {
                //                var path = $@"C:\downloads\outp_{i++}.obj";
//                path += ".obj";
                path += ".dae";

                if (AssimpModelExporter.IsAssimpAvailable())
                {
                    AssimpModelExporter.ExportToFile(
                        path,
                        meta,
                        null,
                        ModelExporter.ModelExportOption.ExportAllLod |
                        ModelExporter.ModelExportOption.YAxisUp |
                        ModelExporter.ModelExportOption.FixBoneForBlender |
//                        ModelExporter.ModelExportOption.ExportTextures |
                        ModelExporter.ModelExportOption.LargerSize |
                        ModelExporter.ModelExportOption.NegYAxisForward
                    );
                }
                else
                {
                    //ModelExporter.ExportToFile(path, Asset, skeleton, option);
                }
            }
        }

        var dbg = 2;
    }
}

