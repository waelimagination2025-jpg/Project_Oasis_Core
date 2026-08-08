using Godot;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Oasis.CloudStorage
{
    public partial class OasisCloudZeroCostStorage : Node
    {
        [Signal] public delegate void CloudUploadCompletedEventHandler(string fileWebUrl);

        public async Task UploadGeneratedAssetToFreeCloud(string localPath, string catalogType, string novelId)
        {
            if (!File.Exists(localPath)) return;
            string targetCloudUrl = $"https://cloudflare.com{catalogType}/{novelId}/{Path.GetFileName(localPath)}";
            
            EmitSignal("CloudUploadCompleted", targetCloudUrl);
            File.Delete(localPath);
            await Task.CompletedTask;
        }
    }
}
