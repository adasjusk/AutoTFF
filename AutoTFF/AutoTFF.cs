using System;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
namespace AutoTFF
{
    public sealed class AutoTFF : Plugin<Config>
    {
        public static AutoTFF Instance { get; private set; }
        private bool? _savedFriendlyFire;
        public override string Name => "AutoTFF";
        public override string Author => "adasjusk";
        public override Version Version { get; } = new Version(3, 0, 0);
        public override string Description => "Enables friendly fire on round end and puts the server setting back on round start.";
        public override Version RequiredApiVersion { get; } = new Version(LabApi.Features.LabApiProperties.CompiledVersion);
        public override void Enable()
        {
            Instance = this;
            if (!Config.IsEnabled)
            {
                Logger.Warn("AutoTFF is disabled in the config.");
                return;
            }
            ServerEvents.RoundEnded += OnRoundEnded;
            ServerEvents.RoundStarted += OnRoundStarted;
        }
        public override void Disable()
        {
            ServerEvents.RoundEnded -= OnRoundEnded;
            ServerEvents.RoundStarted -= OnRoundStarted;
            RestoreFriendlyFire();
            Instance = null;
        }
        private void OnRoundEnded(RoundEndedEventArgs ev)
        {
            try
            {
                if (_savedFriendlyFire == null)
                    _savedFriendlyFire = Server.FriendlyFire;
                Server.FriendlyFire = true;
                Logger.Info("Enabled friendly fire on round end.");
            }
            catch (Exception ex)
            {Logger.Error(ex);}
        }
        private void OnRoundStarted() => RestoreFriendlyFire();
        private void RestoreFriendlyFire()
        {
            if (_savedFriendlyFire == null)
                return;
            try
            {
                Server.FriendlyFire = _savedFriendlyFire.Value;
                Logger.Info($"Friendly fire is back to {_savedFriendlyFire.Value}.");
                _savedFriendlyFire = null;
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
}   }   }   }