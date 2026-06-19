import { useEffect, useState } from "react";
import api from "../api/api";
import UserList from "../components/UserList";
import MessageList from "../components/MessageList";
import MessageInput from "../components/MessageInput";
import { createConnection } from "../services/signalr";
import "../styles/chat.css";

export default function Chat() {

    const [users, setUsers] =
        useState([]);

    const [selectedUser,
        setSelectedUser] =
        useState(null);

    const [messages,
        setMessages] =
        useState([]);

    const [connection,
        setConnection] =
        useState(null);

    useEffect(() => {

        loadUsers();

        connectSignalR();

    }, []);

    const loadUsers =
        async () => {

            try {

                const response =
                    await api.get("/users");

                setUsers(response.data);

            } catch (error) {

                console.log(error);
            }
        };

    const logout = () => {

        localStorage.removeItem(
            "token");

        window.location.replace("/");
    };

    const connectSignalR =
        async () => {

            try {

                const token =
                    localStorage.getItem(
                        "token");

                const conn =
                    createConnection(token);

                conn.on(
                    "ReceiveMessage",
                    (message) => {

                        setMessages(prev =>
                            [...prev, message]);
                    });
                conn.on(
                    "MessageSent",
                    (message) => {

                        setMessages(prev =>
                            [...prev, message]);
                    });

                await conn.start();

                console.log(
                    "SignalR Connected");

                setConnection(conn);

            }
            catch (error) {

                console.log(error);
            }
        };

    const selectUser =
        async (user) => {

            try {

                setSelectedUser(user);

                const response =
                    await api.get(
                        `/chat/history/${user.id}`);

                setMessages(
                    response.data);

            }
            catch (error) {

                console.log(error);
            }
        };

    const sendMessage =
        async (text) => {

            if (!selectedUser)
                return;

            if (!connection)
            {
                alert(
                    "SignalR not connected");
                return;
            }

            await connection.invoke(
                "SendMessage",
                selectedUser.id,
                text);
        };

    return (

        <div className="chat-layout">

            {/* Sidebar */}

            <div className="sidebar">

                <div className="sidebar-top">

                    Chat Application

                </div>

                <UserList
                    users={users}
                    onSelect={selectUser}
                />

            </div>

            {/* Main Chat */}

            <div className="chat-section">

                <div className="chat-header">

                    <div>

                        {
                            selectedUser
                                ?
                                selectedUser.name
                                :
                                "Select User"
                        }

                    </div>

                    <button
                        className="logout-btn"
                        onClick={logout}
                    >
                        Logout
                    </button>

                </div>

                {
                    selectedUser
                        ?
                        <>
                            <MessageList
                                messages={messages}
                            />

                            <MessageInput
                                onSend={
                                    sendMessage
                                }
                            />
                        </>
                        :
                        <div
                            style={{
                                flex: 1,
                                display: "flex",
                                justifyContent:
                                    "center",
                                alignItems:
                                    "center",
                                fontSize:
                                    "22px",
                                color:
                                    "#777"
                            }}
                        >
                            Select a user to start chatting
                        </div>
                }

            </div>

        </div>
    );
}