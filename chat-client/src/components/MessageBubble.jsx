export default function MessageBubble({
    message,
    mine
})
{
    return(
        <div
            className={
                mine
                ?
                "message sent"
                :
                "message received"
            }
        >
            {message.message}
        </div>
    );
}