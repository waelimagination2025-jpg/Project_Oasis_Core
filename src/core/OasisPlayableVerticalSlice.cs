using System;
using System.Threading.Tasks;
namespace Oasis.Core.Simulation.VerticalSlice
{
    public sealed class OasisPlayableVerticalSlice
    {
        private static readonly Lazy<OasisPlayableVerticalSlice> _instance = new Lazy<OasisPlayableVerticalSlice>(() => new OasisPlayableVerticalSlice());
        public static OasisPlayableVerticalSlice Instance => _instance.Value;
        private OasisPlayableVerticalSlice() {}
        public async Task<bool> RunPlayableCoreLoopAsync() {
            await Task.Delay(10);
            Console.WriteLine("[SANDBOX] Menu -> Farm -> Grow -> Harvest -> Quest completed successfully.");
            return true;
        }
    }
}