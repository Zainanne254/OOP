using System;

class CropRotation
{
    
    public string CropName { get; set; }
    public bool IsNitrogenFixer { get; set; }
    public bool IsNitrogenDepleter { get; set; }

    
    public string GetNextCrop()
    {
        if (IsNitrogenDepleter)
        {
            return "Beans (Nitrogen Fixer)";
        }
        else if (IsNitrogenFixer)
        {
            return "Leafy Greens (Lettuce/Spinach)";
        }
        else
        {
            return "Carrots or Root Crops";
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Crop Rotation System ===");

        CropRotation bed1 = new CropRotation
        {
            CropName = "Tomatoes",
            IsNitrogenDepleter = true,
            IsNitrogenFixer = false
        };

        CropRotation bed2 = new CropRotation
        {
            CropName = "Beans",
            IsNitrogenDepleter = false,
            IsNitrogenFixer = true
        };

        CropRotation bed3 = new CropRotation
        {
            CropName = "Carrots",
            IsNitrogenDepleter = false,
            IsNitrogenFixer = false
        };

        Console.WriteLine("\nBed 1:");
        Console.WriteLine("Current Crop: " + bed1.CropName);
        Console.WriteLine("Next Crop: " + bed1.GetNextCrop());

        Console.WriteLine("\nBed 2:");
        Console.WriteLine("Current Crop: " + bed2.CropName);
        Console.WriteLine("Next Crop: " + bed2.GetNextCrop());

        Console.WriteLine("\nBed 3:");
        Console.WriteLine("Current Crop: " + bed3.CropName);
        Console.WriteLine("Next Crop: " + bed3.GetNextCrop());
    }
}
