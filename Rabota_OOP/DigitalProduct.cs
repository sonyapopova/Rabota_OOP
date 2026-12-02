using System;
using System.Collections.Generic;
using System.Text;
namespace Marketplace.Domain;


public class DigitalProduct : Product
{
    private int fileSizeMb;
    public string DownloadUrl { get; init; } = string.Empty;

    public int FileSizeMb
    {
        get => fileSizeMb;
        init
        {
            EnsureFileSize(value);
            fileSizeMb = value;
        }
    }
    public string GetFullInfo()
    {
        return $"{base.GetDescription()}, Размер файла: { FileSizeMb}МБ";
        
    }
    public override string GetInfo()
    {
        return $"{base.GetInfo()}, Размер: {FileSizeMb} МБ";
    }

    private static void EnsureFileSize(int fileSizeMb)
    {
        if (fileSizeMb <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fileSizeMb), "Размер файла должен быть больше нуля.");
        }
    }
}

