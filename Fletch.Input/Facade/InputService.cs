using Fletch.Input.Abstractions.Backends;

namespace Fletch.Input.Facade
{
    internal static class InputService
    {
        private static IInputBackend? inputBackend;

        internal static IInputBackend InputBackend => inputBackend ?? throw new InvalidOperationException("Input has not been initialized.");

        internal static void Initialize(IInputBackend concreteBackend)
        {
            inputBackend = concreteBackend;
        }
    }
}