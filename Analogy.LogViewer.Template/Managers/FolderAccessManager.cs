using Analogy.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Analogy.LogViewer.Template.Managers
{
    public class FolderAccessManager : IAnalogyFoldersAccess
    {
#pragma warning disable SA1309 // Field names should not begin with underscore
        private static readonly Lazy<FolderAccessManager> _instance = new Lazy<FolderAccessManager>();

        public virtual event EventHandler? RootFolderChanged;

        public static FolderAccessManager Instance => _instance.Value;
        private IAnalogyFoldersAccess? FoldersAccess { get; set; }

        public void SetFolderAccess(IAnalogyFoldersAccess foldersAccess)
        {
            FoldersAccess = foldersAccess;
#pragma warning disable MA0091 // Sender should be 'this' for instance events
            foldersAccess.RootFolderChanged += (s, e) => RootFolderChanged?.Invoke(s, e);
#pragma warning restore MA0091 // Sender should be 'this' for instance events
        }

        public string GetConfigurationFilePath(string configFile) => FoldersAccess!.GetConfigurationFilePath(configFile);

        public bool TryGetConfigurationFilePathFromAnyValidLocation(string configFile, out string finalLocation)
            => FoldersAccess!.TryGetConfigurationFilePathFromAnyValidLocation(configFile, out finalLocation);

        public string WriteableRootFolder => FoldersAccess!.WriteableRootFolder;
        public string ConfigurationsFolder => FoldersAccess!.ConfigurationsFolder;
    }
}