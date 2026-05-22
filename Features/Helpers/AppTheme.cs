using MudBlazor;

namespace LibraryManagement.Features.Helpers
{
    public static class AppTheme
    {
        public static MudTheme WinterChillTheme => new MudTheme
        {
            PaletteLight = new PaletteLight
            {
                Primary = "#4F7C82",
                Secondary = "#93B1B5",
                Tertiary = "#B8E3E9",
                AppbarBackground = "#0B2E33",
                AppbarText = "#FFFFFF",
                DrawerBackground = "#F8FBFC",
                DrawerText = "#0B2E33",
                Background = "#F0F4F5",
                Surface = "#FFFFFF",
                TextPrimary = "#0B2E33",
                TextSecondary = "#4F7C82",
                ActionDefault = "#4F7C82",
                ActionDisabled = "#BDC3C7",
                ActionDisabledBackground = "#ECF0F1",
                Divider = "#D5DBDB",
                TableStriped = "#F4F7F8"
            },
            PaletteDark = new PaletteDark
            {
                Primary = "#B8E3E9",
                Secondary = "#93B1B5",
                Tertiary = "#4F7C82",
                AppbarBackground = "#0B2E33",
                AppbarText = "#FFFFFF",
                Background = "#0B2E33",
                Surface = "#113A40",
                DrawerBackground = "#0B2E33",
                DrawerText = "#B8E3E9",
                TextPrimary = "#B8E3E9",
                TextSecondary = "#93B1B5"
            }
        };
    }
}
