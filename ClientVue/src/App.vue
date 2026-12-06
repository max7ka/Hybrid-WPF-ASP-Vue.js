<template>
  <div>
    <nav>
      <router-link to="/">Home</router-link>
      <router-link to="/about">About</router-link>
      <router-link to="/fetch">Fetch</router-link>
      <router-link to="/signalr">SignalR</router-link>
    </nav>
    <router-view />
  </div>
</template>