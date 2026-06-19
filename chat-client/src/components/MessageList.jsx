import { useEffect, useRef } from "react";

export default function MessageList({
    messages
})
{
    const bottomRef =
        useRef(null);

    const currentUserId =
        localStorage.getItem(
            "userId");

    useEffect(() => {

        bottomRef.current
            ?.scrollIntoView({
                behavior: "smooth"
            });

    }, [messages]);

    return (

        <div className="messages">

            {
                messages.map(
                    (m, index) =>
                    {
                        const isMine =
                            m.senderId?.toLowerCase()
                            ===
                            currentUserId?.toLowerCase();

                        return (

                            <div
                                key={index}
                                className={
                                    isMine
                                        ? "message-row sent-row"
                                        : "message-row received-row"
                                }
                            >

                                <div
                                    className={
                                        isMine
                                            ? "message sent"
                                            : "message received"
                                    }
                                >

                                    <div>
                                        {m.message}
                                    </div>

                                    <div
                                        className="message-time"
                                    >
                                        {
                                            new Date(
                                                m.sentAt
                                            ).toLocaleTimeString(
                                                [],
                                                {
                                                    hour: "2-digit",
                                                    minute: "2-digit"
                                                }
                                            )
                                        }
                                    </div>

                                </div>

                            </div>

                        );
                    })
            }

            <div ref={bottomRef}></div>

        </div>
    );
}