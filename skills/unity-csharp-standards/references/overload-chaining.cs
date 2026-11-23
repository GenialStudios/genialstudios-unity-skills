using System;
using UnityEngine;

namespace GenialStudios.UI.Notifications
{
    public readonly struct MessageContent
    {
        public readonly string Text;

        public MessageContent(string text) => Text = text;
    }

    public readonly struct MessageData
    {
        public readonly MessageContent Content;
        public readonly Action OnConfirm;

        public MessageData(MessageContent content, Action onConfirm = null)
        {
            Content = content;
            OnConfirm = onConfirm ?? (() => { });
        }

        public MessageData(string text, Action onConfirm = null)
            : this(new MessageContent(text), onConfirm) { }
    }

    public class NotificationView : MonoBehaviour
    {
        public void ShowMessage(string text) => ShowMessage(new MessageContent(text));

        public void ShowMessage(MessageContent content) => ShowMessage(new MessageData(content));

        public void ShowMessage(MessageData messageData)
        {
            if (string.IsNullOrEmpty(messageData.Content.Text)) return;
            messageData.OnConfirm.Invoke();
        }
    }
}

