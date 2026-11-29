using Fletch.Assets.Audio.Abstractions;
using Fletch.Assets.Audio.Decoders;
using Fletch.Assets.Audio.Loaders;
using Fletch.Audio.Abstractions.Assets;
using Fletch.Audio.Model.AudioData;
using Fletch.Platform.Abstractions.Paths;

namespace Fletch.Assets.Audio.Providers
{
    internal sealed class AudioAssetProvider : IAudioAssetProvider, IDisposable
    {
        private readonly AudioDataLoader audioLoader;

        private readonly IPathProvider pathProvider;

        private readonly List<IAudioDecoder> audioDecoders = new List<IAudioDecoder>();

        public AudioAssetProvider(IPathProvider pathProvider)
        {
            this.pathProvider = pathProvider;

            WavDecoder wavDecoder = new WavDecoder();

            audioDecoders.Add(wavDecoder);

            audioLoader = new AudioDataLoader(audioDecoders);
        }

        public PCMAudioData LoadAudioData(string key) // TODO Make into an Async task, also handle exceptions
        {
            return audioLoader.Load(pathProvider.ResolveAssetPath(key));
        }

        public void Dispose()
        {
            foreach (IAudioDecoder decoder in audioDecoders)
            {
                if (decoder is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            audioDecoders.Clear();
        }
    }
}
