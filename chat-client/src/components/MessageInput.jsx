import { useState }
from "react";

import EmojiPicker
from "emoji-picker-react";

export default function MessageInput({
    onSend
})
{
    const [message,
        setMessage] =
        useState("");

    const [showEmoji,
        setShowEmoji] =
        useState(false);

    const send = () =>
    {
        if (!message.trim())
            return;

        onSend(message);

        setMessage("");
    };

    return (

        <div
            className="message-input"
        >

            <button
                className="emoji-btn"
                onClick={() =>
                    setShowEmoji(
                        !showEmoji)}
            >
                😊
            </button>

            {
                showEmoji &&
                <div
                    className="emoji-picker"
                >
                    <EmojiPicker
                        onEmojiClick={
                            (emojiData) =>
                            {
                                setMessage(
                                    prev =>
                                        prev +
                                        emojiData.emoji
                                );
                            }
                        }
                    />
                </div>
            }

            <input
                value={message}
                placeholder="Type a message..."
                onChange={(e) =>
                    setMessage(
                        e.target.value)}
                onKeyDown={(e) =>
                {
                    if (e.key === "Enter")
                    {
                        send();
                    }
                }}
            />

            <button
                onClick={send}
            >
                Send
            </button>

        </div>
    );
}