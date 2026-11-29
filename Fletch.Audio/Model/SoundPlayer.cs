using Fletch.Audio.Components;
using Fletch.Audio.Model.Flags;
using System.Numerics;

namespace Fletch.Audio.Model
{
    /// <summary>
    /// Represents a controllable sound instance.
    /// </summary>
    public sealed class SoundPlayer
    {
        /// <summary>
        /// Parent audio source.
        /// </summary>
        public AudioSource? ParentAudioSource { get; private set; }

        /// <summary>
        /// Represents the dirty flags for the sound player.
        /// </summary>
        internal SoundPlayerDirtyFlags DirtyFlags { get; set; } = SoundPlayerDirtyFlags.All;

        /// <summary>
        /// Sound volume, must be a positive value.
        /// </summary>
        public float Volume
        {
            get => volume;
            set => SetFieldAndDirty(ref volume, value, SoundPlayerDirtyFlags.Volume);
        }

        /// <summary>
        /// Sound pitch, must be a postive value.
        /// </summary>
        public float Pitch
        {
            get => pitch;
            set => SetFieldAndDirty(ref pitch, value, SoundPlayerDirtyFlags.Pitch);
        }

        /// <summary>
        /// If the audio plays spatialy.
        /// </summary>
        public bool IsSpatial
        {
            get => isSpatial;
            set => SetFieldAndDirty(ref isSpatial, value, SoundPlayerDirtyFlags.Spatialization);
        }

        /// <summary>
        /// Whether the sound loops.
        /// </summary>
        public bool IsLooping
        {
            get => isLooping;
            set => SetFieldAndDirty(ref isLooping, value, SoundPlayerDirtyFlags.Looping);
        }

        /// <summary>
        /// Whether playback has been requested and is actively playing audio.
        /// </summary>
        public bool IsPlaying { get; private set; } = false;

        private float volume = 1f;

        private float pitch = 1f;

        private bool isSpatial = true;

        private bool isLooping = false;

        /// <summary>
        /// Backend source handle.
        /// </summary>
        internal ISoundSourceHandle? SourceHandle { get; private set; }

        /// <summary>
        /// Backend buffer handle.
        /// </summary>
        internal ISoundBufferHandle? BufferHandle { get; private set; }

        /// <summary>
        /// Whether the sound can be played.
        /// </summary>
        private bool IsReadyToPlay => SourceHandle != null && BufferHandle != null;

        private bool preLoadPlayCommanded = false;

        private bool initialized = false;

        private Vector2 lastReadPosition = Vector2.Zero;

        private bool disposed = false;

        private readonly List<AudioEffect> effects = new List<AudioEffect>();

        /// <summary>
        /// Creates a sound player.
        /// </summary>
        internal SoundPlayer() { }

        /// <summary>
        /// Initializes the sound player with its parent source.
        /// </summary>
        /// <param name="parentSource">Parent audio source.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="parentSource"/> is null.
        /// </exception>
        internal void Initialize(AudioSource parentSource)
        {
            ParentAudioSource = parentSource ?? throw new ArgumentNullException(nameof(parentSource));

            initialized = true;
        }

        /// <summary>
        /// Assigns the backend sound buffer.
        /// </summary>
        /// <param name="bufferHandle">Sound buffer handle.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="bufferHandle"/> is null.
        /// </exception>
        internal void AssignSoundBuffer(ISoundBufferHandle bufferHandle)
        {
            BufferHandle = bufferHandle ?? throw new ArgumentNullException(nameof(bufferHandle));

            if (preLoadPlayCommanded)
            {
                PlaySound();
            }
        }

        /// <summary>
        /// Assigns the backend sound source.
        /// </summary>
        /// <param name="sourceHandle">Sound source handle.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="sourceHandle"/> is null.
        /// </exception>
        internal void AssignSoundSource(ISoundSourceHandle sourceHandle)
        {
            SourceHandle = sourceHandle ?? throw new ArgumentNullException(nameof(sourceHandle));

            if (preLoadPlayCommanded)
            {
                PlaySound();
            }
        }

        internal void OnUpdate()
        {
            ObjectDisposedException.ThrowIf(disposed, this);

            if (initialized)
            {
                Vector2 positionalOffset = lastReadPosition - ParentAudioSource!.GameObject.Transform.WorldPosition;

                if (positionalOffset.Length() > 0.001f)
                {
                    DirtyFlags |= SoundPlayerDirtyFlags.Position;
                    lastReadPosition = ParentAudioSource!.GameObject.Transform.WorldPosition;
                }
            }
        }

        /// <summary>
        /// Plays the sound.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this sound player is disposed.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when this sound player is not initialized.
        /// </exception>
        public void PlaySound() //TODO Make it sync its state before playing
        {
            ObjectDisposedException.ThrowIf(disposed, this);

            CheckInitialized();

            if (!IsReadyToPlay)
            {
                preLoadPlayCommanded = true;
                return;
            }

            preLoadPlayCommanded = false;

            ParentAudioSource?.PlaySoundPlayer(this);

            IsPlaying = true;
        }

        /// <summary>
        /// Stops the sound.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this sound player is disposed.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when this sound player is not initialized.
        /// </exception>
        public void StopSound()
        {
            ObjectDisposedException.ThrowIf(disposed, this);

            CheckInitialized();

            if (!IsReadyToPlay)
            {
                preLoadPlayCommanded = false;
                IsPlaying = false;
                return;
            }

            ParentAudioSource?.StopSoundPlayer(this);

            IsPlaying = false;
        }

        /// <summary>
        /// Pauses the sound.
        /// </summary>
        /// <exception cref="ObjectDisposedException">
        /// Thrown when this sound player is disposed.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when this sound player is not initialized.
        /// </exception>
        public void PauseSound()
        {
            ObjectDisposedException.ThrowIf(disposed, this);

            CheckInitialized();

            if (!IsReadyToPlay)
            {
                preLoadPlayCommanded = false;
                IsPlaying = false;
                return;
            }

            ParentAudioSource?.PauseSoundPlayer(this);

            IsPlaying = false;
        }

        /*
        /// <summary>
        /// Adds an audio effect.
        /// </summary>
        /// <typeparam name="T">Audio effect type.</typeparam>
        /// <returns>Created audio effect.</returns>
        public AudioEffect AddAudioEffect<T>() where T : AudioEffect
        {
            CheckInitialized();

            throw new NotImplementedException();
        }

        
        /// <summary>
        /// Gets audio effects.
        /// </summary>
        /// <returns>Audio effects.</returns>
        internal IReadOnlyList<AudioEffect> GetAudioEffects()
        {
            return effects;
        }
        */

        /// <summary>
        /// Checks whether the sound player is initialized.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when this sound player is not initialized.
        /// </exception>
        private void CheckInitialized()
        {
            if (!initialized || ParentAudioSource == null)
            {
                throw new InvalidOperationException("SoundPlayer must be initialized with a parent before use.");
            }
        }

        private void SetFieldAndDirty<T>(ref T field, T value, SoundPlayerDirtyFlags flag)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;
            DirtyFlags |= flag;
        }

        /// <summary>
        /// Clears the current dirty state of the player.
        /// </summary>
        public void ClearDirty()
        {
            DirtyFlags = SoundPlayerDirtyFlags.None;
        }

        /// <summary>
        /// Switch to destroy later, like how I did rigidbody distruction.
        /// </summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;

            if (ParentAudioSource == null)
            {
                return;
            }

            ParentAudioSource.ReleaseSoundPlayer(this);
        }
    }
}