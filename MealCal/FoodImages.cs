using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Resources;

namespace MealCal;

// One image catalog for all student menu and reward cards. It reuses the original embedded Designer photos.
internal static class FoodImages
{
    private static readonly ResourceManager MenuResources = new ComponentResourceManager(typeof(UserFoodControl));
    private static readonly ResourceManager HomeResources = new ComponentResourceManager(typeof(HomeControl));
    private static readonly Dictionary<string, (ResourceManager Resources, string Name)> Photos = new(StringComparer.Ordinal)
    {
        ["hotsilog"] = (MenuResources, "pictureBox80.Image"),
        ["longsilog"] = (MenuResources, "pictureBox1.Image"),
        ["tapsilog"] = (MenuResources, "pictureBox81.Image"),
        ["tocilog"] = (MenuResources, "pictureBox2.Image"),
        ["cornsilog"] = (MenuResources, "pictureBox87.Image"),
        ["bangsilog"] = (MenuResources, "pictureBox88.Image"),
        ["spamsilog"] = (MenuResources, "pictureBox3.Image"),
        ["shanghaisilog"] = (MenuResources, "pictureBox4.Image"),
        ["malingsilog"] = (MenuResources, "pictureBox5.Image"),
        ["hamonadosilog"] = (MenuResources, "pictureBox6.Image"),
        ["porksilog"] = (MenuResources, "pictureBox7.Image"),
        ["chicksilog"] = (MenuResources, "pictureBox8.Image"),
        ["adobosilog"] = (MenuResources, "pictureBox9.Image"),
        ["burgersilog"] = (MenuResources, "pictureBox10.Image"),
        ["sisigsilog"] = (MenuResources, "pictureBox11.Image"),
        ["vcut"] = (MenuResources, "pictureBox12.Image"),
        ["piattos"] = (MenuResources, "pictureBox13.Image"),
        ["cloverchips"] = (MenuResources, "pictureBox14.Image"),
        ["nova"] = (MenuResources, "pictureBox15.Image"),
        ["chippy"] = (MenuResources, "pictureBox16.Image"),
        ["cheezy"] = (MenuResources, "pictureBox17.Image"),
        ["pillows"] = (MenuResources, "pictureBox18.Image"),
        ["oishiprawncrackers"] = (MenuResources, "pictureBox19.Image"),
        ["nagaraya"] = (MenuResources, "pictureBox20.Image"),
        ["mobys"] = (MenuResources, "pictureBox21.Image"),
        ["hamcheesesandwich"] = (MenuResources, "pictureBox22.Image"),
        ["clubsandwich"] = (MenuResources, "pictureBox23.Image"),
        ["eggsandwich"] = (MenuResources, "pictureBox24.Image"),
        ["classicburger"] = (MenuResources, "pictureBox25.Image"),
        ["coke"] = (MenuResources, "pictureBox26.Image"),
        ["royal"] = (MenuResources, "pictureBox27.Image"),
        ["mountaindew"] = (MenuResources, "pictureBox28.Image"),
        ["healthtea"] = (MenuResources, "pictureBox29.Image"),
        ["sprite"] = (MenuResources, "pictureBox30.Image"),
        ["chuckie"] = (MenuResources, "pictureBox31.Image"),
        ["zestojuice"] = (MenuResources, "pictureBox32.Image"),
        ["c2greentea"] = (MenuResources, "pictureBox33.Image"),
        ["bottledwater"] = (MenuResources, "pictureBox34.Image"),
        ["porktonkatsu"] = (HomeResources, "pictureBox5.Image"),
        ["spammusubi"] = (HomeResources, "pictureBox6.Image"),
        ["cheesybaconsilog"] = (HomeResources, "pictureBox7.Image"),
        ["steamedsiomai"] = (HomeResources, "pictureBox8.Image"),
        ["hungariansilog"] = (HomeResources, "pictureBox9.Image"),
        ["nuggetsilog"] = (HomeResources, "pictureBox10.Image"),
    };
    private static readonly Dictionary<string, Image> Cached = new(StringComparer.Ordinal);
    private static readonly Lazy<Image> Placeholder = new(CreatePlaceholder);

    // Match punctuation and explicitly known alternate spellings without changing the actual database item name.
    internal static string Key(string? name)
    {
        string key = new string((name ?? "").Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
        return key switch
        {
            "chukie" => "chuckie",
            "c2green" => "c2greentea",
            "oishicrackers" => "oishiprawncrackers",
            "hamncheese" or "hamcheese" => "hamcheesesandwich",
            "clubhousebread" or "clubhousesandwich" => "clubsandwich",
            "burger" => "classicburger",
            "nuggetssilog" => "nuggetsilog",
            _ => key
        };
    }

    // Loads an authentic photo by item name, using the current embedded Designer image resource.
    internal static Image? FindPhoto(string? name)
    {
        string key = Key(name);
        if (Cached.TryGetValue(key, out var existing)) return existing;
        if (!Photos.TryGetValue(key, out var resource)) return null;
        try
        {
            if (resource.Resources.GetObject(resource.Name) is Image image)
            {
                Cached[key] = image;
                return image;
            }
        }
        catch (MissingManifestResourceException) { }
        catch (ArgumentException) { }
        return null;
    }

    // An unknown product gets an honest placeholder, never an unrelated menu photo or blank gray box.
    internal static Image GetPhoto(string? name) => FindPhoto(name) ?? Placeholder.Value;

    // Creates the neutral fallback artwork once; no external dependencies or files are needed.
    private static Image CreatePlaceholder()
    {
        var bitmap = new Bitmap(300, 180);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Color.FromArgb(247, 248, 249));
        using var pen = new Pen(Color.FromArgb(143, 155, 163), 4);
        using var brush = new SolidBrush(Color.DarkSlateGray);
        using var font = new Font("Segoe UI", 16, FontStyle.Regular, GraphicsUnit.Pixel);
        using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        graphics.DrawRectangle(pen, 118, 35, 64, 48);
        graphics.DrawEllipse(pen, 128, 44, 10, 10);
        graphics.DrawLines(pen, new[] { new Point(121, 76), new Point(140, 59), new Point(153, 69), new Point(165, 55), new Point(179, 76) });
        graphics.DrawString("Photo unavailable", font, brush, new RectangleF(0, 96, 300, 36), centered);
        return bitmap;
    }
}
