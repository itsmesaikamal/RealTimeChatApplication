export default function UserList({
    users,
    onSelect
})
{
    return (
        <>
            {
                users.map(user => (

                    <div
                        key={user.id}
                        className="user-item"
                        onClick={() =>
                            onSelect(user)}
                    >

                        <div
                            className="avatar"
                        >
                            {
                                user.name
                                    ?.charAt(0)
                                    ?.toUpperCase()
                            }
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
        </>
    );
}