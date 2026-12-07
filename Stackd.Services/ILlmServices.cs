namespace Stackd.Services
{
    /// <summary>
    /// Author: AC 991786295
    /// The external LLM dependency, behind an interface so the business logic that uses it
    /// (ComponentRepository) never depends on a specific provider and can be tested with a fake.
    /// </summary>
    public interface ILlmServices
    {
        /// <summary>
        /// Sends a prompt to the LLM and returns its answer as JSON text shaped by the given schema.
        /// </summary>
        /// <param name="prompt">The full prompt text.</param>
        /// <param name="responseSchema">The JSON schema the answer must follow.</param>
        /// <returns>The LLM's answer, a JSON string matching <paramref name="responseSchema"/>.</returns>
        Task<string> GenerateJsonAsync(string prompt, object responseSchema);
    }
}
