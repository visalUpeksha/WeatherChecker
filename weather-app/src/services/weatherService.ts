import axios from 'axios';
import type { WeatherData } from '../types/WeatherTypes';

export const fetchWeather = async (lat: number, lon: number): Promise<WeatherData> => {
  const response = await axios.get(`https://localhost:7055/weather?latitude=${lat}&longitude=${lon}`);
  return response.data as WeatherData;
};
