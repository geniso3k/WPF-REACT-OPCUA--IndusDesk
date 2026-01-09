import { Card, Box, Typography } from "@mui/material";
import ThermostatIcon from "@mui/icons-material/Thermostat";
import { useEffect, useState } from "react";

export default function TemperatureCard({demander}) {
  const [temp, setTemp] = useState(0);
  const [history, setHistory] = useState([]);

  useEffect(() => {
    const interval = setInterval(() =>{
        demander("temperature");
    }, 500);
    
    const handler = (event) => {
      const message = event.data;

      if (message.Type === "temperature") {
        const value = Number(message.Information);
        if (Number.isNaN(value)) return;

        setTemp(value);
        setHistory((prev) => [...prev, value].slice(-40));
      }
    };

    window.chrome.webview.addEventListener("message", handler);
    return () =>{
        clearInterval(interval);
      window.chrome.webview.removeEventListener("message", handler);
    }
  }, []);

  return (
    <Card
      sx={{
        width: 260,
        height: 140,
        p: 2,
        color: "white",
        borderRadius: 3,
        background: "linear-gradient(135deg, #2563eb, #3b82f6)",
        boxShadow: 6,
      }}
    >
      {/* Header */}
      <Box display="flex" alignItems="center" gap={1}>
        <ThermostatIcon />
        <Typography variant="subtitle2">Temperature</Typography>
      </Box>

      {/* Value */}
      <Typography
        variant="h4"
        sx={{ fontWeight: "bold", mt: 1 }}
      >
        {temp.toFixed(1)}°C
      </Typography>

      {/* Sparkline */}
      <Box sx={{ mt: 1 }}>
        
        <svg width="100%" height="30">
        <text
      x="2"
      y="9"
      fill="rgba(255,255,255,1)"
      fontSize="8"
      dominantBaseline="middle"
    >
      0°
    </text>
          <line
      x1="0"
      y1="15"
      x2="260"
      y2="15"
      stroke="rgba(255,255,255,0.4)"
      strokeDasharray="4 4"
      strokeWidth="1"
    />
          <polyline
            fill="none"
            stroke="rgba(255,255,255,0.9)"
            strokeWidth="2"
            points={history
            .map((v, i) => {
              const x = (i / (history.length - 1)) * 260;
              const y = 30 - ((v + 2) / 4) * 30;
              return `${x},${y}`;
            })
            .join(" ")}

          />
        </svg>
      </Box>
    </Card>
  );
}
