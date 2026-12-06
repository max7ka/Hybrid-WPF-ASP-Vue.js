<script setup>
import { ref, onMounted } from 'vue'

const data = ref(null)
const forecasts = ref()
const files = ref()

// Obtener datos iniciales
onMounted(() => {
  fetch(`${import.meta.env.VITE_API_URL}/api/demo`)
    .then(res => res.json())
    .then(result => data.value = result)

  populateWeatherData()
  getFiles()
})

const populateWeatherData = async () => {
  const response = await fetch(`${import.meta.env.VITE_API_URL}/weatherforecast`)
  if (response.ok) {
    forecasts.value = await response.json()
  }
}

const getFiles = async () => {
  const response = await fetch(`${import.meta.env.VITE_API_URL}/files`)
  if (response.ok) {
    files.value = await response.json()
  }
}
</script>

<template>
  <div>
    <h1>{{ data?.message || 'empty' }}</h1>

    <div v-if="forecasts === undefined || files === undefined">
      <p>
        <em>Loading... Please refresh once the ASP.NET backend has started.
        </em>
      </p>
    </div>

    <div v-else>
      <ul>
        <h2>Weather forecast</h2>
        <li v-for="forecast in forecasts" :key="forecast">
          <div>date {{forecast.date}}</div>
          <div>temp {{forecast.temperatureC}}</div>
          <div>{{forecast.summary}}</div>
        </li>
      </ul>
      <ul>
        <h2>Files</h2>
        <li v-for="file in files" :key="file">
          {{ file }}
        </li>
      </ul>
    </div>
  </div>
</template>

