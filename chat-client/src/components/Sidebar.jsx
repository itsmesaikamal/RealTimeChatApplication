export default function Sidebar({
    users,
    onSelect
})
{
    return(
        <div className="sidebar">

            <div className="sidebar-header">
                Chats
            </div>

            {
                users.map(user=>(
                    <div
                        key={user.id}
                        className="user-item"
                        onClick={() =>
                            onSelect(user)}
                    >

                        <div className="avatar">
                            {user.name[0]}
                        </div>

                        <div>

                            <div>
                                {user.name}
                            </div>

                            <small>
                                Online
                            </small>

                        </div>

                    </div>
                ))
            }

        </div>
    );
}