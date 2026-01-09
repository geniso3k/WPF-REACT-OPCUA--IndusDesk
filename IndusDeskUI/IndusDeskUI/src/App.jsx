import { Box, List, ListItemButton, ListItemText, Card } from "@mui/material";
import {useEffect, useState} from "react"
import TemperatureCard from "./Components/TemperatureCard";


function App() {
  
const [connection,setConnection] = useState(false);
function ask(type, texte = null) {
  window.chrome.webview.postMessage({
    Type: type,
    Texte: texte
  });
}


useEffect(() => {
  ask("isConnected");

  const event = (event) => {
    const message = event.data;

    switch (message.Type) {
      case "isConnected":
        setConnection(message.Information);
        break;

      case "ERROR":
        alert(message.Texte);
        break;
    }

  };

  window.chrome.webview.addEventListener("message", event);

  return () => {
    window.chrome.webview.removeEventListener("message", event);
  }

}, []);
  return (
    <Box
      sx={{
        display: "flex",
        width: "100%",
        height: "95vh",
      }}
    >
      {/* NAVBAR */}
      <Box
        sx={{
          width: 200,              
          bgcolor: "#1e293b",
          color: "white",
          p: 2,
        }}
      >
        <List>
          <ListItemButton >
          {!connection &&  <ListItemText primary="Is connecting..." />}
          {connection && <ListItemText primary="Connected" />}
          </ListItemButton>
          <ListItemButton selected>
            <ListItemText primary="Dashboard" />
          </ListItemButton>
          <ListItemButton>
            <ListItemText primary="Settings" />
          </ListItemButton>
        </List>
      </Box>


      {/* CONTENU */}
      <Box
        sx={{
          flexGrow: 1,            
          bgcolor: "#0f172a",
          p: 3,
        }}
      >
        <Card sx={{ p: 2 }}>
          <TemperatureCard demander={ask} />
      </Card>
      </Box>
    </Box>
  );
}

export default App;
