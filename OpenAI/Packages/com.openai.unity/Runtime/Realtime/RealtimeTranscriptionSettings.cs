// Licensed under the MIT License. See LICENSE in the project root for license information.

using Newtonsoft.Json;
using OpenAI.Models;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Scripting;

namespace OpenAI.Realtime
{
    [Preserve]
    public sealed class RealtimeTranscriptionSettings
    {
        [Preserve]
        public RealtimeTranscriptionSettings(
            Model model = null,
            string language = null,
            RealtimeTranscriptionDelay? delay = null,
            string prompt = null,
            IEnumerable<string> languages = null,
            IEnumerable<string> keywords = null)
        {
            Model = string.IsNullOrWhiteSpace(model?.Id) ? Models.Model.GPT_Realtime_Whisper : model;
            Language = language;
            Delay = delay;
            Prompt = prompt;
            Languages = languages?.ToList();
            Keywords = keywords?.ToList();
        }

        [Preserve]
        [JsonConstructor]
        internal RealtimeTranscriptionSettings(
            [JsonProperty("model")] string model,
            [JsonProperty("language")] string language = null,
            [JsonProperty("delay")] RealtimeTranscriptionDelay? delay = null,
            [JsonProperty("prompt")] string prompt = null,
            [JsonProperty("languages")] List<string> languages = null,
            [JsonProperty("keywords")] List<string> keywords = null)
        {
            Model = string.IsNullOrWhiteSpace(model) ? Models.Model.GPT_Realtime_Whisper : model;
            Language = language;
            Delay = delay;
            Prompt = prompt;
            Languages = languages;
            Keywords = keywords;
        }

        [Preserve]
        [JsonProperty("model")]
        public string Model { get; }

        [Preserve]
        [JsonProperty("language", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Language { get; }

        [Preserve]
        [JsonProperty("delay", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public RealtimeTranscriptionDelay? Delay { get; }

        [Preserve]
        [JsonProperty("prompt", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string Prompt { get; }

        /// <summary>
        /// Expected languages (ISO 639-1 codes such as "de"). Used by gpt-live-transcribe instead of <see cref="Language"/>; do not set both.
        /// </summary>
        [Preserve]
        [JsonProperty("languages", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public IReadOnlyList<string> Languages { get; }

        /// <summary>
        /// Literal terms the transcription should recognize (gpt-live-transcribe). One line each, without '&lt;' or '&gt;'.
        /// </summary>
        [Preserve]
        [JsonProperty("keywords", DefaultValueHandling = DefaultValueHandling.Ignore)]
        public IReadOnlyList<string> Keywords { get; }
    }
}
