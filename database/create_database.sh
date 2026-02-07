#!/bin/bash
echo "Creating NGLI Organogram Database..."
sqlite3 ngli_structure.db < ngli_structure.sql
echo "Database created successfully!"
echo ""
echo "Verifying database..."
sqlite3 ngli_structure.db "SELECT COUNT(*) FROM Companies;"
echo "companies loaded."
