using PixelCrushers.DialogueSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomPitchedTypewriterEffect : TextMeshProTypewriterEffect
{
    private float _minimumPitch;
    private float _maximumPitch;

    public override void StartTyping(string text, int fromIndex = 0)
    {
        // Look up character's MinPitch and MaxPitch field values in the Dialogue Database
        var actorName = DialogueManager.currentConversationState.subtitle.speakerInfo.nameInDatabase;
        var actor = DialogueManager.masterDatabase.GetActor(actorName);
        if (actor.FieldExists("MinimumPitch"))
        {
            Debug.Log("field exists");
            _minimumPitch = actor.LookupFloat("MinimumPitch");
            _maximumPitch = actor.LookupFloat("MaximumPitch");
        }
        else
        {
            _minimumPitch = _maximumPitch = 1;
        }

        base.StartTyping(text, fromIndex);
    }

    protected override void PlayCharacterAudio()
    {
        // Set a random pitch:
        audioSource.pitch = Random.Range(_minimumPitch, _maximumPitch);

        // Then do the regular play audio:
        base.PlayCharacterAudio();
    }
}
