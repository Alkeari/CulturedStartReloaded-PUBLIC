using System;
using System.Net.Http;
using System.Threading.Tasks;
using CulturedStartReloaded.Helpers;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.Services
{
    public sealed class UpdateNoticeService
    {
        private const string UpdateUrl = "https://alkeari.com/updates/cultured-start-reloaded.json";

        private readonly Version _current;
        private volatile Version? _newer;
        private bool _started;
        private bool _shown;

        public UpdateNoticeService(Version current)
        {
            _current = UpdateCheck.Normalize(current);
        }

        // One request per game start, off the main thread; any failure leaves the player with no notice and nothing else.
        public void Start()
        {
            if (_started)
            {
                return;
            }
            _started = true;
            Task.Run(async () =>
            {
                try
                {
                    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                    _newer = UpdateCheck.NewerVersion(_current, await client.GetStringAsync(UpdateUrl).ConfigureAwait(false));
                }
                catch (Exception)
                {
                    _newer = null;
                }
            });
        }

        // Called from the main thread, where the game's message log may be written.
        public void ShowIfReady()
        {
            var newer = _newer;
            if (_shown || newer == null)
            {
                return;
            }
            _shown = true;
            var text = new TextObject("{=CSR_UpdateNotice}Cultured Start Reloaded {NEWER} is out. You are running {CURRENT}.");
            text.SetTextVariable("NEWER", newer.ToString(3));
            text.SetTextVariable("CURRENT", _current.ToString(3));
            InformationManager.DisplayMessage(new InformationMessage(text.ToString()));
        }
    }
}
