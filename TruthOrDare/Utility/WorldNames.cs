using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace TruthOrDare.Utility;

public static class WorldNames
{
    public static string NameOf(RowRef<World> world)
    {
        if (world.RowId == 0 || !world.IsValid)
            return "";

        return world.Value.Name.ExtractText();
    }
}
