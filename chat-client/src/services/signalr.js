import * as signalR
from "@microsoft/signalr";
import { API_URL }
from "../config";
export const createConnection =
(token) =>
{
    return new signalR.HubConnectionBuilder()
            .withUrl(
                `${import.meta.env.VITE_API_URL}/chatHub`,
            {
                accessTokenFactory:
                    () => token
            })
        .withAutomaticReconnect()
        .build();
};