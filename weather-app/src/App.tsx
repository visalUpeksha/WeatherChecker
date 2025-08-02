import { useState } from 'react';
import './App.css';
import WeatherForm from './components/WeatherForm';
import WeatherResult from './components/WeatherResult';
import { fetchWeather } from './services/weatherService';
import type { WeatherData } from './types/WeatherTypes';

function App() {
  const [weatherData, setWeatherData] = useState<WeatherData | null>(null);
  const [error, setError] = useState('');

  const handleWeatherSubmit = async (lat: number, lon: number) => {
    try {
      const data = await fetchWeather(lat, lon);
      setWeatherData(data);
      setError('');
    } catch (err) {
      setError('Failed to fetch weather data');
      setWeatherData(null);
    }
  };

  return (
    <div className="container">
      <h1 style={{ textAlign: 'center' }}>Weather Checker</h1>
      <WeatherForm onSubmit={handleWeatherSubmit} />
      {error && <p style={{ color: 'red', textAlign: 'center' }}>{error}</p>}
      {weatherData && <WeatherResult data={weatherData} />}
    </div>
  );
}

export default App;
