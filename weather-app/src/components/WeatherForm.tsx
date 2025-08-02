import React, { useState } from 'react';

interface WeatherFormProps {
  onSubmit: (lat: number, lon: number) => void;
}

const WeatherForm: React.FC<WeatherFormProps> = ({ onSubmit }) => {
  const [latitude, setLatitude] = useState('');
  const [longitude, setLongitude] = useState('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(parseFloat(latitude), parseFloat(longitude));
  };

  return (
    <form onSubmit={handleSubmit} style={{ textAlign: 'center', marginBottom: '2rem' }}>
      <div>
        <input
          type="number"
          placeholder="Latitude"
          value={latitude}
          onChange={(e) => setLatitude(e.target.value)}
          required
        />
      </div>
      <div style={{ marginTop: '1rem' }}>
        <input
          type="number"
          placeholder="Longitude"
          value={longitude}
          onChange={(e) => setLongitude(e.target.value)}
          required
        />
      </div>
      <button style={{ marginTop: '1.5rem' }} type="submit">Check Weather</button>
    </form>
  );
};

export default WeatherForm;
