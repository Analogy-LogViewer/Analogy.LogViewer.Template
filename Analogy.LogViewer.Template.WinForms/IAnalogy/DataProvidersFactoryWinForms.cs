using Analogy.Interfaces.WinForms.Factories;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace Analogy.LogViewer.Template.WinForms
{
    public abstract class DataProvidersFactoryWinForms : DataProvidersFactory, IAnalogyDataProvidersFactoryWinForms
    {
#pragma warning disable MA0016 // Prefer using collection abstraction instead of implementation
        public Dictionary<Guid, Image?> SmallImages { get; } = [];
        public Dictionary<Guid, Image?> LargeImages { get; } = [];
#pragma warning restore MA0016 // Prefer using collection abstraction instead of implementation
        public Image? GetDataFactorySmallImage(Guid componentId)
        {
            SmallImages.TryGetValue(componentId, out var img);
            return img;
        }
        public Image? GetDataFactoryLargeImage(Guid componentId)
        {
            LargeImages.TryGetValue(componentId, out var img);
            return img;
        }
    }
}