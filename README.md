# IndusDesk Monitor

A desktop dashboard that shows live values from an OPC UA server, the kind of server used to connect industrial machines.
I built it to learn how a C# application and a React interface can work together.

## Features

- Connects to an OPC UA server and reads a value every 500 ms
- Shows the current value and a small live chart of the last 40 values
- Displays the connection status

The project runs against a simulation server, so the "temperature" on screen is a simulated signal.

## How it works

```mermaid
flowchart LR
    A[React interface] <-- JSON messages --> B[C# / WPF app]
    B -- reads values --> C[OPC UA server]
```

The React interface runs inside the WPF window through WebView2. The two sides talk with small JSON messages.

## Built with

C# · .NET 8 · WPF · WebView2 · OPC UA (Opc.UaFx) · React · Vite · Material UI

## Run it

You need Windows, the .NET 8 SDK, Node.js and an OPC UA simulation server.

1. Start the simulation server and put its address in `IndusDesk Monitor/OPCUA/OpcUaClient.cs`.
2. Start the interface:

   ```bash
   cd IndusDeskUI/IndusDeskUI
   npm install
   npm run dev
   ```

3. Open `IndusDesk Monitor/IndusDesk Monitor.sln` in Visual Studio and run it.
