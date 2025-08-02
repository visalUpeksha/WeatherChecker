import React from 'react';
import type { WeatherData } from '../types/WeatherTypes';

interface WeatherResultProps {
  data: WeatherData;
}

const WeatherResult: React.FC<WeatherResultProps> = ({ data }) => {
  if (!data) return null;

  return (
    <div style={{ textAlign: 'center' }}>
      <h2>Weather Details</h2>
      <p><strong>Temperature:</strong> {data.currentTemperature} °C</p>
      <p><strong>Condition:</strong> {data.weatherCondition}</p>
      <p><strong>Wind Speed:</strong> {data.windSpeed.toFixed(1)} km/h</p>
      {data.recommendation && (
        <p><strong>Recommendation:</strong> {data.recommendation}</p>
      )}
    </div>
  );
};

export default WeatherResult;
