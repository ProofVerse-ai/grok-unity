
using UnityEngine;
using System.Threading.Tasks;
using Grok.Unity;

public class Quickstart : MonoBehaviour
{
    async void Start()
    {
        var client = new GrokClient();
        try
        {
            var response = await client.ChatAsync("Say hello from Unity");
            if (response?.choices != null && response.choices.Count > 0)
            {
                Debug.Log("[Grok] " + response.choices[0].message.content);
            }
            else
            {
                Debug.LogWarning("[Grok] Empty response");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("[Grok] Error: " + ex.Message);
        }
    }
}
