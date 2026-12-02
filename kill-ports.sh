#!/bin/bash

PORTS=(5177 7136 5128)

for PORT in "${PORTS[@]}"; do
  PID=$(lsof -ti tcp:$PORT)
  if [ -n "$PID" ]; then
    echo "Matando processo na porta $PORT (PID $PID)..."
    kill -9 $PID
  else
    echo "Porta $PORT já está livre."
  fi
done

echo "Pronto."
